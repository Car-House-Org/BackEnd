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

namespace Car_House.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> userManager;
    private readonly AppDbContext dbContext;
    private readonly ITokenService tokenService;
    private readonly JwtOptions jwt;

    public AuthService(UserManager<AppUser> userManager, AppDbContext dbContext, ITokenService tokenService, IOptions<JwtOptions> jwt)
    {
        this.userManager = userManager;
        this.dbContext = dbContext;
        this.tokenService = tokenService;
        this.jwt = jwt.Value;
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



        var user = new AppUser
        {
            FullName = $"{registerCustomerDto.FirstName.Trim()} {registerCustomerDto.LastName.Trim()}",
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
}
