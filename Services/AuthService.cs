using System;
using Car_House.DTOs;
using Car_House.Helpers;
using Car_House.Interfaces;
using Car_House.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Car_House.Models.Enums;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace Car_House.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> userManager;
    private readonly AppDbContext dbContext;
    private readonly ITokenService tokenService;
    private readonly JwtOptions jwt;
    private readonly GoogleAuthOptions googleAuth;



    public AuthService(UserManager<AppUser> userManager, AppDbContext dbContext, ITokenService tokenService, IOptions<JwtOptions> jwt, IOptions<GoogleAuthOptions> googleAuth)
    {
        this.userManager = userManager;
        this.dbContext = dbContext;
        this.tokenService = tokenService;
        this.jwt = jwt.Value;
        this.googleAuth = googleAuth.Value;
    }

    public async Task<AuthResponseDto> GoogleAuthAsync(GoogleAuthDto googleAuthDto, string? deviceInfo, string? ipAddress)
    {
        if (googleAuth.AllowedClientIds is null || googleAuth.AllowedClientIds.Length == 0)
            throw new InvalidOperationException("Google authentication is not configured on the server.");


        GoogleJsonWebSignature.Payload payload;
        try
        {
            var settings = new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = googleAuth.AllowedClientIds
            };
            payload = await GoogleJsonWebSignature.ValidateAsync(googleAuthDto.IdToken, settings);
        }
        catch (InvalidJwtException)
        {
            throw new UnauthorizedAccessException("Invalid or expired Google token.");
        }

        if (string.IsNullOrWhiteSpace(payload.Email) || !payload.EmailVerified)
            throw new UnauthorizedAccessException("Google account email is not verified.");

        var normalizedEmail = payload.Email.Trim().ToLower();

        var user = await userManager.FindByLoginAsync("Google", payload.Subject);

        if (user is not null)
        {
            var existingCustomer = await dbContext.Customers.FirstOrDefaultAsync(c => c.UserId == user.Id);

            if (user.AccountStatus != AccountStatus.Active)
                throw new UnauthorizedAccessException("Your account is currently locked or disabled.");

            if (await userManager.IsLockedOutAsync(user))
                throw new UnauthorizedAccessException("Too many failed attempts. Please try again later.");

            if (existingCustomer?.IsBanned == true)
                throw new UnauthorizedAccessException("Your account has been banned.");

            var existingRoles = await userManager.GetRolesAsync(user);

            if (existingRoles.Count == 0)
                throw new UnauthorizedAccessException("Account has no assigned role");

            var (loginAccessToken, loginExpiresAt) = tokenService.GenerateAccessToken(user, existingRoles);
            var (loginRawRefresh, loginRefreshHash) = tokenService.GenerateRefreshToken();

            dbContext.RefreshTokens.Add(new RefreshToken
            {
                UserId = user.Id,
                TokenHash = loginRefreshHash,
                DeviceInfo = deviceInfo,
                IpAddress = ipAddress,
                ExpiresAtUtc = DateTime.UtcNow.AddDays(jwt.RefreshTokenDays),
                CreatedAtUtc = DateTime.UtcNow
            });

            user.LastLoginAtUtc = DateTime.UtcNow;
            await dbContext.SaveChangesAsync();

            return new AuthResponseDto
            {
                UserId = user.Id,
                CustomerId = existingCustomer?.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Roles = existingRoles,
                AccessToken = loginAccessToken,
                AccessTokenExpiresAtUtc = loginExpiresAt,
                RefreshToken = loginRawRefresh
            };
        }


        if (await userManager.FindByEmailAsync(normalizedEmail) is not null)
            throw new InvalidOperationException("An Account with this email already exists. Please sign in with your password");

        var fullName = !string.IsNullOrWhiteSpace(payload.Name) ? payload.Name.Trim() : normalizedEmail.Split('@')[0];

        if (fullName.Length > 120)
            fullName = fullName[..120];

        var firstName = !string.IsNullOrWhiteSpace(payload.GivenName) ? payload.GivenName.Trim() : null;
        var lastName = !string.IsNullOrWhiteSpace(payload.FamilyName) ? payload.FamilyName.Trim() : null;
        if (firstName?.Length > 60) firstName = firstName[..60];
        if (lastName?.Length > 60) lastName = lastName[..60];

        user = new AppUser
        {
            FullName = fullName,
            FirstName = firstName,
            LastName = lastName,
            ProfilePictureUrl = !string.IsNullOrWhiteSpace(payload.Picture) && payload.Picture.Length <= 2048 ? payload.Picture : null,
            UserName = normalizedEmail,
            Email = normalizedEmail,
            EmailConfirmed = true, // Verified by Google
            CreatedAtUtc = DateTime.UtcNow,
            LastLoginAtUtc = DateTime.UtcNow
        };

        await using var tx = await dbContext.Database.BeginTransactionAsync();

        var createResult = await userManager.CreateAsync(user); // passwordless (passwordHash = null)

        if (!createResult.Succeeded)
        {
            var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
            throw new ArgumentException(errors);
        }

        var loginResult = await userManager.AddLoginAsync(
            user,
            new UserLoginInfo("Google", payload.Subject, "Google")
        );

        if (!loginResult.Succeeded)
            throw new Exception("Failed to link Google account.");

        var roleResult = await userManager.AddToRoleAsync(user, Roles.Customer);
        if (!roleResult.Succeeded)
            throw new Exception("Failed to assign customer role.");

        var customer = new Customer { UserId = user.Id };
        dbContext.Customers.Add(customer);
        var roles = new List<string> { Roles.Customer };

        var (accessToken, expiresAtUtc) = tokenService.GenerateAccessToken(user, roles);
        var (rawRefreshToken, refreshtokenHash) = tokenService.GenerateRefreshToken();

        dbContext.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshtokenHash,
            DeviceInfo = deviceInfo,
            IpAddress = ipAddress,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(jwt.RefreshTokenDays),
            CreatedAtUtc = DateTime.UtcNow
        });

        await dbContext.SaveChangesAsync();
        await tx.CommitAsync();

        return new AuthResponseDto
        {
            UserId = user.Id,
            CustomerId = customer.Id,
            FullName = user.FullName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Roles = roles,
            AccessToken = accessToken,
            AccessTokenExpiresAtUtc = expiresAtUtc,
            RefreshToken = rawRefreshToken
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto, string? deviceInfo, string? ipAddress)
    {
        var (type, normalized) = IdentifierHelper.Parse(loginDto.Identifier);

        if (type == IdentifierType.Invalid)
            throw new ArgumentException("Please Enter a valid Email or Phone Number");


        AppUser? user = type == IdentifierType.Email
            ? await dbContext.Users
                    .Include(u => u.CustomerProfile)
                    .FirstOrDefaultAsync(u => u.NormalizedEmail == userManager.NormalizeEmail(normalized))
            : await dbContext.Users
                    .Include(u => u.CustomerProfile)
                    .FirstOrDefaultAsync(u => u.PhoneNumber == normalized);


        if (user is null)
            throw new UnauthorizedAccessException("Invalid email/phone or password");


        if (user.AccountStatus != AccountStatus.Active)
            throw new UnauthorizedAccessException("your Account is currently locked or disabled");

        if (await userManager.IsLockedOutAsync(user))
            throw new UnauthorizedAccessException("Too many failed attempts. please try again later.");

        if (user.CustomerProfile?.IsBanned == true)
            throw new UnauthorizedAccessException("Your account has been Banned");

        var validPassword = await userManager.CheckPasswordAsync(user, loginDto.Password);

        if (!validPassword)
        {
            await userManager.AccessFailedAsync(user); // increments failed count for lockout

            throw new UnauthorizedAccessException("Invalid email/phone or password");

        }

        await userManager.ResetAccessFailedCountAsync(user);


        var roles = await userManager.GetRolesAsync(user);

        if (roles.Count == 0)
            throw new UnauthorizedAccessException("Account has no assigned role");


        var (accessToken, expiresAtUtc) = tokenService.GenerateAccessToken(user, roles);
        var (rawRefreshToken, refreshtokenHash) = tokenService.GenerateRefreshToken();


        dbContext.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshtokenHash,
            DeviceInfo = deviceInfo,
            IpAddress = ipAddress,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(jwt.RefreshTokenDays),
            CreatedAtUtc = DateTime.UtcNow
        });

        user.LastLoginAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync();

        return new AuthResponseDto
        {
            UserId = user.Id,
            CustomerId = user.CustomerProfile?.Id,
            FullName = user.FullName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Roles = roles,
            AccessToken = accessToken,
            AccessTokenExpiresAtUtc = expiresAtUtc,
            RefreshToken = rawRefreshToken
        };
    }

    public async Task<AuthResponseDto> RegisterCustomerAsync(RegisterCustomerDto registerCustomerDto, string? deviceInfo, string? ipAddress)
    {
        var (type, normalized) = IdentifierHelper.Parse(registerCustomerDto.Identifier);

        if (type == IdentifierType.Invalid)
            throw new ArgumentException("Please enter a valid email or phone number");



        if (type == IdentifierType.Email && await userManager.FindByEmailAsync(normalized) is not null)
            throw new InvalidOperationException("This email is already registered");


        if (type == IdentifierType.Phone && await dbContext.Users.AnyAsync(u => u.PhoneNumber == normalized))
            throw new InvalidOperationException("This phone number is already registered.");



        var firstName = registerCustomerDto.FirstName.Trim();
        var lastName = registerCustomerDto.LastName.Trim();

        var user = new AppUser
        {
            FullName = $"{firstName} {lastName}",
            FirstName = firstName,
            LastName = lastName,
            UserName = normalized,
            Email = type == IdentifierType.Email ? normalized : null,
            PhoneNumber = type == IdentifierType.Phone ? normalized : null,
            CreatedAtUtc = DateTime.UtcNow,
            LastLoginAtUtc = DateTime.UtcNow
        };

        await using var tx = await dbContext.Database.BeginTransactionAsync(); // It opens a transaction so you can group multiple database operations together. 

        var result = await userManager.CreateAsync(user, registerCustomerDto.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(";", result.Errors.Select(e => e.Description));
            throw new ArgumentException(errors);
        }

        var roleResult = await userManager.AddToRoleAsync(user, Roles.Customer);
        if (!roleResult.Succeeded)
            throw new Exception("Failed to assign cutomer role");

        var customer = new Customer { UserId = user.Id };

        dbContext.Customers.Add(customer);

        var roles = new List<string> { Roles.Customer };
        var (accessToken, expiresAtUtc) = tokenService.GenerateAccessToken(user, roles);
        var (rawRefreshToken, refreshtokenHash) = tokenService.GenerateRefreshToken();

        dbContext.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshtokenHash,
            DeviceInfo = deviceInfo,
            IpAddress = ipAddress,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(jwt.RefreshTokenDays),
            CreatedAtUtc = DateTime.UtcNow
        });

        await dbContext.SaveChangesAsync();
        await tx.CommitAsync();


        return new AuthResponseDto
        {
            UserId = user.Id,
            CustomerId = customer.Id,
            FullName = user.FullName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Roles = roles,
            AccessToken = accessToken,
            AccessTokenExpiresAtUtc = expiresAtUtc,
            RefreshToken = rawRefreshToken
        };

    }

    public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto refreshTokenDto, string? deviceInfo, string? ipAddress)
    {
        if (string.IsNullOrWhiteSpace(refreshTokenDto.RefreshToken))
            throw new ArgumentException("Refresh token is required.");

        var incomingHash = tokenService.HashToken(refreshTokenDto.RefreshToken.Trim());

        var storedToken = await dbContext.RefreshTokens
            .Include(rt => rt.User)
                .ThenInclude(u => u.CustomerProfile)
            .SingleOrDefaultAsync(rt => rt.TokenHash == incomingHash);

        if (storedToken is null)
            throw new UnauthorizedAccessException("Invalid refresh token.");

        if (storedToken.IsRevoked)
        {
            if (storedToken.ReplacedByTokenId.HasValue)
            {
                var reuseDetectedAt = DateTime.UtcNow;
                var activeTokens = await dbContext.RefreshTokens
                    .Where(rt => rt.UserId == storedToken.UserId && rt.RevokedAtUtc == null && rt.ExpiresAtUtc > reuseDetectedAt)
                    .ToListAsync();

                foreach (var token in activeTokens)
                {
                    token.RevokedAtUtc = reuseDetectedAt;
                }

                if (activeTokens.Count > 0)
                {
                    await dbContext.SaveChangesAsync();
                }

                throw new UnauthorizedAccessException("Refresh token reuse detected. All active sessions have been revoked. Please sign in again.");
            }

            throw new UnauthorizedAccessException("Refresh token has been revoked. Please sign in again.");
        }

        if (storedToken.IsExpired)
            throw new UnauthorizedAccessException("Refresh token has expired. Please sign in again.");

        var user = storedToken.User;

        if (user.AccountStatus != AccountStatus.Active)
            throw new UnauthorizedAccessException("Your account is currently locked or disabled.");

        if (await userManager.IsLockedOutAsync(user))
            throw new UnauthorizedAccessException("Too many failed attempts. Please try again later.");

        if (user.CustomerProfile?.IsBanned == true)
            throw new UnauthorizedAccessException("Your account has been banned.");

        var roles = await userManager.GetRolesAsync(user);

        if (roles.Count == 0)
            throw new UnauthorizedAccessException("Account has no assigned role.");

        var now = DateTime.UtcNow;
        var (newAccessToken, accessTokenExpiresAtUtc) = tokenService.GenerateAccessToken(user, roles);
        var (newRawRefreshToken, newRefreshTokenHash) = tokenService.GenerateRefreshToken();

        var resolvedDeviceInfo = string.IsNullOrWhiteSpace(deviceInfo) ? storedToken.DeviceInfo : deviceInfo;
        if (resolvedDeviceInfo?.Length > 256)
            resolvedDeviceInfo = resolvedDeviceInfo[..256];

        var resolvedIpAddress = string.IsNullOrWhiteSpace(ipAddress) ? storedToken.IpAddress : ipAddress;
        if (resolvedIpAddress?.Length > 45)
            resolvedIpAddress = resolvedIpAddress[..45];

        var newRefreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = newRefreshTokenHash,
            DeviceInfo = resolvedDeviceInfo,
            IpAddress = resolvedIpAddress,
            ExpiresAtUtc = now.AddDays(jwt.RefreshTokenDays),
            CreatedAtUtc = now
        };

        await using var tx = await dbContext.Database.BeginTransactionAsync();

        dbContext.RefreshTokens.Add(newRefreshToken);

        storedToken.RevokedAtUtc = now;
        storedToken.ReplacedByTokenId = newRefreshToken.Id;
        storedToken.ReplacedByToken = newRefreshToken;

        await dbContext.SaveChangesAsync();
        await tx.CommitAsync();

        return new AuthResponseDto
        {
            UserId = user.Id,
            CustomerId = user.CustomerProfile?.Id,
            FullName = user.FullName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Roles = roles,
            AccessToken = newAccessToken,
            AccessTokenExpiresAtUtc = accessTokenExpiresAtUtc,
            RefreshToken = newRawRefreshToken
        };
    }

    public async Task LogoutAsync(RefreshTokenDto refreshTokenDto, Guid userId)
    {
        if (string.IsNullOrWhiteSpace(refreshTokenDto.RefreshToken))
            throw new ArgumentException("Refresh token is required.");

        var incomingHash = tokenService.HashToken(refreshTokenDto.RefreshToken.Trim());

        var storedToken = await dbContext.RefreshTokens
            .SingleOrDefaultAsync(rt => rt.TokenHash == incomingHash);

        if (storedToken is null || storedToken.UserId != userId)
            throw new UnauthorizedAccessException("Invalid refresh token.");

        if (!storedToken.IsRevoked)
        {
            storedToken.RevokedAtUtc = DateTime.UtcNow;
            await dbContext.SaveChangesAsync();
        }
    }
}
