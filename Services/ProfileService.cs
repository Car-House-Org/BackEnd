using System.Text.RegularExpressions;
using Car_House.DTOs;
using Car_House.Helpers;
using Car_House.Interfaces;
using Car_House.Models;
using Car_House.Models.Enums;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Services;

public class ProfileService : IProfileService
{
    private const long MaxAvatarSizeBytes = 5 * 1024 * 1024; // 5 MB
    private static readonly HashSet<string> AllowedAvatarExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    private readonly UserManager<AppUser> userManager;
    private readonly AppDbContext dbContext;
    private readonly IWebHostEnvironment environment;

    public ProfileService(UserManager<AppUser> userManager, AppDbContext dbContext, IWebHostEnvironment environment)
    {
        this.userManager = userManager;
        this.dbContext = dbContext;
        this.environment = environment;
    }

    public async Task<ProfileResponseDto> GetProfileAsync(Guid userId)
    {
        var user = await LoadActiveUserAsync(userId);
        return await BuildProfileResponseAsync(user);
    }

    public async Task<ProfileResponseDto> UpdateProfileAsync(Guid userId, UpdateProfileDto dto)
    {
        var user = await LoadActiveUserAsync(userId);

        var firstName = dto.FirstName?.Trim() ?? string.Empty;
        var lastName = dto.LastName?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("First name and last name are required.");

        if ($"{firstName} {lastName}".Length > 120)
            throw new ArgumentException("Combined full name cannot exceed 120 characters.");

        if (!string.IsNullOrWhiteSpace(dto.PhoneNumber))
        {
            var normalizedPhone = NormalizeEgyptPhone(dto.PhoneNumber);

            if (!string.Equals(user.PhoneNumber, normalizedPhone, StringComparison.Ordinal))
            {
                var phoneTaken = await dbContext.Users
                    .AnyAsync(u => u.PhoneNumber == normalizedPhone && u.Id != userId);

                if (phoneTaken)
                    throw new InvalidOperationException("This phone number is already registered to another account.");

                // Keep UserName in sync for phone-only accounts that have no email
                if (string.IsNullOrWhiteSpace(user.Email) && string.Equals(user.UserName, user.PhoneNumber, StringComparison.Ordinal))
                {
                    user.UserName = normalizedPhone;
                    user.NormalizedUserName = userManager.NormalizeName(normalizedPhone);
                }

                user.PhoneNumber = normalizedPhone;
                user.PhoneNumberConfirmed = false;
            }
        }
        else
        {
            if (string.IsNullOrWhiteSpace(user.Email))
                throw new ArgumentException("Phone number cannot be removed when no email address is linked to your account.");

            user.PhoneNumber = null;
            user.PhoneNumberConfirmed = false;
        }

        if (dto.DateOfBirth.HasValue)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            if (dto.DateOfBirth.Value > today || dto.DateOfBirth.Value.Year < 1900)
                throw new ArgumentException("Please enter a valid date of birth.");
        }

        user.FirstName = firstName;
        user.LastName = lastName;
        user.FullName = $"{firstName} {lastName}";
        user.DateOfBirth = dto.DateOfBirth;
        user.UpdatedAtUtc = DateTime.UtcNow;

        if (user.GarageOwnerProfile is not null && dto.BusinessName is not null)
        {
            user.GarageOwnerProfile.BusinessName = string.IsNullOrWhiteSpace(dto.BusinessName)
                ? null
                : dto.BusinessName.Trim();
        }

        await dbContext.SaveChangesAsync();

        return await BuildProfileResponseAsync(user);
    }

    public async Task<ProfileResponseDto> UploadProfilePictureAsync(Guid userId, IFormFile file)
    {
        var user = await LoadActiveUserAsync(userId);

        if (file is null || file.Length == 0)
            throw new ArgumentException("Please upload a non-empty image file.");

        if (file.Length > MaxAvatarSizeBytes)
            throw new ArgumentException("Profile picture cannot exceed 5 MB.");

        var extension = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedAvatarExtensions.Contains(extension))
            throw new ArgumentException("Only JPG, PNG, and WebP images are allowed.");

        await using var stream = file.OpenReadStream();
        if (!await HasValidImageSignatureAsync(stream, extension))
            throw new ArgumentException("Uploaded file content is not a valid image.");

        stream.Position = 0;

        var webRoot = string.IsNullOrWhiteSpace(environment.WebRootPath)
            ? Path.Combine(environment.ContentRootPath, "wwwroot")
            : environment.WebRootPath;

        var avatarsDir = Path.Combine(webRoot, "uploads", "avatars");
        Directory.CreateDirectory(avatarsDir);

        var safeFileName = $"{userId:N}_{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var destinationPath = Path.Combine(avatarsDir, safeFileName);

        await using (var output = File.Create(destinationPath))
        {
            await stream.CopyToAsync(output);
        }

        DeleteLocalAvatarIfPresent(webRoot, user.ProfilePictureUrl);

        user.ProfilePictureUrl = $"/uploads/avatars/{safeFileName}";
        user.UpdatedAtUtc = DateTime.UtcNow;

        await dbContext.SaveChangesAsync();

        return await BuildProfileResponseAsync(user);
    }

    public async Task<ProfileResponseDto> DeleteProfilePictureAsync(Guid userId)
    {
        var user = await LoadActiveUserAsync(userId);

        if (!string.IsNullOrWhiteSpace(user.ProfilePictureUrl))
        {
            var webRoot = string.IsNullOrWhiteSpace(environment.WebRootPath)
                ? Path.Combine(environment.ContentRootPath, "wwwroot")
                : environment.WebRootPath;

            DeleteLocalAvatarIfPresent(webRoot, user.ProfilePictureUrl);

            user.ProfilePictureUrl = null;
            user.UpdatedAtUtc = DateTime.UtcNow;
            await dbContext.SaveChangesAsync();
        }

        return await BuildProfileResponseAsync(user);
    }

    public async Task<ProfileResponseDto> UpdatePreferencesAsync(Guid userId, UpdatePreferencesDto dto)
    {
        if (dto.PreferredLanguage is null && !dto.PrefersDarkMode.HasValue)
            throw new ArgumentException("At least one preference must be provided.");

        var user = await LoadActiveUserAsync(userId);

        if (dto.PreferredLanguage is not null)
        {
            var lang = dto.PreferredLanguage.Trim().ToLowerInvariant();
            user.PreferredLanguage = lang switch
            {
                "en" or "english" => "en",
                "ar" or "arabic" => "ar",
                _ => throw new ArgumentException("Unsupported language. Allowed values are 'en' and 'ar'.")
            };
        }

        if (dto.PrefersDarkMode.HasValue)
        {
            user.PrefersDarkMode = dto.PrefersDarkMode.Value;
        }

        user.UpdatedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync();

        return await BuildProfileResponseAsync(user);
    }

    public async Task ChangePasswordAsync(Guid userId, ChangePasswordDto dto)
    {
        var user = await LoadActiveUserAsync(userId);
        var hasPassword = await userManager.HasPasswordAsync(user);

        if (hasPassword)
        {
            if (string.IsNullOrWhiteSpace(dto.CurrentPassword))
                throw new ArgumentException("Current password is required.");

            var currentValid = await userManager.CheckPasswordAsync(user, dto.CurrentPassword);
            if (!currentValid)
                throw new UnauthorizedAccessException("Current password is incorrect.");

            if (string.Equals(dto.CurrentPassword, dto.NewPassword, StringComparison.Ordinal))
                throw new ArgumentException("New password must be different from your current password.");

            var changeResult = await userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            if (!changeResult.Succeeded)
            {
                var errors = string.Join("; ", changeResult.Errors.Select(e => e.Description));
                throw new ArgumentException(errors);
            }
        }
        else
        {
            var addResult = await userManager.AddPasswordAsync(user, dto.NewPassword);
            if (!addResult.Succeeded)
            {
                var errors = string.Join("; ", addResult.Errors.Select(e => e.Description));
                throw new ArgumentException(errors);
            }
        }

        user.UpdatedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<FavoriteGarageDto>> GetFavoriteGaragesAsync(Guid userId, double? userLatitude, double? userLongitude)
    {
        var user = await LoadActiveUserAsync(userId);
        if (user.CustomerProfile is null)
            throw new InvalidOperationException("Favorite garages are only available for customer accounts.");

        var now = DateTime.UtcNow;

        var favorites = await dbContext.CustomerFavoriteGarages
            .AsNoTracking()
            .Where(f => f.CustomerId == user.CustomerProfile.Id)
            .Include(f => f.Garage)
                .ThenInclude(g => g.PricingRules.Where(pr => pr.IsActive))
            .OrderByDescending(f => f.CreatedAtUtc)
            .ToListAsync();

        if (favorites.Count == 0)
            return Array.Empty<FavoriteGarageDto>();

        var garageIds = favorites.Select(f => f.GarageId).ToList();

        // Count active overlapping capacity holds for accurate "spots left"
        var committedCounts = await dbContext.Reservations
            .AsNoTracking()
            .Where(r => garageIds.Contains(r.GarageId)
                && ((r.Status == ReservationStatus.Confirmed && r.ScheduledStartUtc <= now && r.CapacityHoldEndUtc > now)
                    || (r.Status == ReservationStatus.PendingPayment && r.PaymentDueAtUtc > now && r.ScheduledStartUtc <= now && r.CapacityHoldEndUtc > now)))
            .GroupBy(r => r.GarageId)
            .Select(g => new { GarageId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.GarageId, x => x.Count);

        var result = new List<FavoriteGarageDto>(favorites.Count);

        foreach (var fav in favorites)
        {
            var garage = fav.Garage;
            var activePrice = garage.PricingRules.FirstOrDefault();
            committedCounts.TryGetValue(garage.Id, out var committed);

            var availableSpots = Math.Max(0, garage.TotalCapacity - garage.OccupiedCount - committed);
            var isOpen = garage.ApprovalStatus == GarageApprovalStatus.Approved
                && garage.OperationalStatus == GarageOperationalStatus.Open;

            double? distanceKm = null;
            if (userLatitude.HasValue && userLongitude.HasValue)
            {
                distanceKm = Math.Round(
                    CalculateHaversineKm(
                        userLatitude.Value,
                        userLongitude.Value,
                        (double)garage.Latitude,
                        (double)garage.Longitude),
                    1);
            }

            result.Add(new FavoriteGarageDto
            {
                GarageId = garage.Id,
                Name = garage.Name,
                Address = garage.Address,
                City = garage.City,
                PhotoUrl = garage.PhotoUrl,
                Latitude = garage.Latitude,
                Longitude = garage.Longitude,
                DistanceKm = distanceKm,
                AverageRating = garage.AverageRating,
                ReviewCount = garage.ReviewCount,
                AvailableSpots = availableSpots,
                TotalCapacity = garage.TotalCapacity,
                IsFull = availableSpots == 0,
                IsOpen = isOpen,
                HourlyRate = activePrice?.HourlyRate,
                Currency = activePrice?.Currency ?? "EGP",
                FavoritedAtUtc = fav.CreatedAtUtc
            });
        }

        return result;
    }

    public async Task AddFavoriteGarageAsync(Guid userId, Guid garageId)
    {
        var user = await LoadActiveUserAsync(userId);
        if (user.CustomerProfile is null)
            throw new InvalidOperationException("Favorite garages are only available for customer accounts.");

        var garageExists = await dbContext.Garages.AnyAsync(g => g.Id == garageId);
        if (!garageExists)
            throw new KeyNotFoundException("Garage not found.");

        var alreadyFavorited = await dbContext.CustomerFavoriteGarages
            .AnyAsync(f => f.CustomerId == user.CustomerProfile.Id && f.GarageId == garageId);

        if (!alreadyFavorited)
        {
            dbContext.CustomerFavoriteGarages.Add(new CustomerFavoriteGarage
            {
                CustomerId = user.CustomerProfile.Id,
                GarageId = garageId,
                CreatedAtUtc = DateTime.UtcNow
            });

            await dbContext.SaveChangesAsync();
        }
    }

    public async Task RemoveFavoriteGarageAsync(Guid userId, Guid garageId)
    {
        var user = await LoadActiveUserAsync(userId);
        if (user.CustomerProfile is null)
            throw new InvalidOperationException("Favorite garages are only available for customer accounts.");

        var favorite = await dbContext.CustomerFavoriteGarages
            .SingleOrDefaultAsync(f => f.CustomerId == user.CustomerProfile.Id && f.GarageId == garageId);

        if (favorite is not null)
        {
            dbContext.CustomerFavoriteGarages.Remove(favorite);
            await dbContext.SaveChangesAsync();
        }
    }

    public async Task<NotificationsResponseDto> GetNotificationsAsync(Guid userId, bool unreadOnly = false)
    {
        await EnsureUserActiveAsync(userId);

        var baseQuery = dbContext.Notifications
            .AsNoTracking()
            .Where(n => n.RecipientUserId == userId);

        var unreadCount = await baseQuery.CountAsync(n => !n.IsRead);

        var itemsQuery = unreadOnly ? baseQuery.Where(n => !n.IsRead) : baseQuery;

        var items = await itemsQuery
            .OrderByDescending(n => n.CreatedAtUtc)
            .Take(100)
            .Select(n => new NotificationItemDto
            {
                Id = n.Id,
                Type = n.Type,
                Title = n.Title,
                Message = n.Message,
                RelatedEntityType = n.RelatedEntityType,
                RelatedEntityId = n.RelatedEntityId,
                IsRead = n.IsRead,
                ReadAtUtc = n.ReadAtUtc,
                CreatedAtUtc = n.CreatedAtUtc
            })
            .ToListAsync();

        return new NotificationsResponseDto
        {
            UnreadCount = unreadCount,
            Items = items
        };
    }

    public async Task MarkNotificationAsReadAsync(Guid userId, Guid notificationId)
    {
        await EnsureUserActiveAsync(userId);

        var notification = await dbContext.Notifications
            .SingleOrDefaultAsync(n => n.Id == notificationId && n.RecipientUserId == userId);

        if (notification is null)
            throw new KeyNotFoundException("Notification not found.");

        if (!notification.IsRead)
        {
            notification.IsRead = true;
            notification.ReadAtUtc = DateTime.UtcNow;
            await dbContext.SaveChangesAsync();
        }
    }

    public async Task MarkAllNotificationsAsReadAsync(Guid userId)
    {
        await EnsureUserActiveAsync(userId);

        var unread = await dbContext.Notifications
            .Where(n => n.RecipientUserId == userId && !n.IsRead)
            .ToListAsync();

        if (unread.Count > 0)
        {
            var now = DateTime.UtcNow;
            foreach (var notification in unread)
            {
                notification.IsRead = true;
                notification.ReadAtUtc = now;
            }

            await dbContext.SaveChangesAsync();
        }
    }

    private async Task<AppUser> LoadActiveUserAsync(Guid userId)
    {
        var user = await dbContext.Users
            .Include(u => u.CustomerProfile)
            .Include(u => u.GarageOwnerProfile)
            .SingleOrDefaultAsync(u => u.Id == userId);

        if (user is null || user.AccountStatus != AccountStatus.Active)
            throw new UnauthorizedAccessException("Account is not active or could not be found.");

        if (user.CustomerProfile?.IsBanned == true)
            throw new UnauthorizedAccessException("Your account has been banned.");

        return user;
    }

    private async Task EnsureUserActiveAsync(Guid userId)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .Include(u => u.CustomerProfile)
            .SingleOrDefaultAsync(u => u.Id == userId);

        if (user is null || user.AccountStatus != AccountStatus.Active || user.CustomerProfile?.IsBanned == true)
            throw new UnauthorizedAccessException("Account is not active or could not be found.");
    }

    private async Task<ProfileResponseDto> BuildProfileResponseAsync(AppUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        var (firstName, lastName) = ResolveFirstAndLastName(user);
        var initial = !string.IsNullOrEmpty(firstName)
            ? char.ToUpperInvariant(firstName[0]).ToString()
            : (!string.IsNullOrEmpty(user.FullName) ? char.ToUpperInvariant(user.FullName[0]).ToString() : "?");

        var vehiclesCount = 0;
        var favoriteCount = 0;
        var paymentMethodsCount = 0;

        if (user.CustomerProfile is not null)
        {
            vehiclesCount = await dbContext.Vehicles
                .CountAsync(v => v.CustomerId == user.CustomerProfile.Id && v.IsActive);

            favoriteCount = await dbContext.CustomerFavoriteGarages
                .CountAsync(f => f.CustomerId == user.CustomerProfile.Id);

            paymentMethodsCount = await dbContext.SavedPaymentMethods
                .CountAsync(spm => spm.CustomerId == user.CustomerProfile.Id && spm.IsActive);
        }

        var unreadNotificationsCount = await dbContext.Notifications
            .CountAsync(n => n.RecipientUserId == user.Id && !n.IsRead);

        return new ProfileResponseDto
        {
            UserId = user.Id,
            CustomerId = user.CustomerProfile?.Id,
            GarageOwnerId = user.GarageOwnerProfile?.Id,
            FullName = user.FullName,
            FirstName = firstName,
            LastName = lastName,
            Initials = initial,
            Email = user.Email,
            IsEmailConfirmed = user.EmailConfirmed,
            PhoneNumber = user.PhoneNumber,
            IsPhoneConfirmed = user.PhoneNumberConfirmed,
            DateOfBirth = user.DateOfBirth,
            ProfilePictureUrl = user.ProfilePictureUrl,
            HasPassword = !string.IsNullOrEmpty(user.PasswordHash),
            PreferredLanguage = string.IsNullOrWhiteSpace(user.PreferredLanguage) ? "en" : user.PreferredLanguage,
            PrefersDarkMode = user.PrefersDarkMode,
            Roles = roles,
            BusinessName = user.GarageOwnerProfile?.BusinessName,
            IsOwnerVerified = user.GarageOwnerProfile?.IsVerified,
            VehiclesCount = vehiclesCount,
            FavoriteGaragesCount = favoriteCount,
            PaymentMethodsCount = paymentMethodsCount,
            UnreadNotificationsCount = unreadNotificationsCount,
            CreatedAtUtc = user.CreatedAtUtc
        };
    }

    private static (string FirstName, string LastName) ResolveFirstAndLastName(AppUser user)
    {
        if (!string.IsNullOrWhiteSpace(user.FirstName) || !string.IsNullOrWhiteSpace(user.LastName))
        {
            return (user.FirstName ?? string.Empty, user.LastName ?? string.Empty);
        }

        var trimmed = user.FullName?.Trim() ?? string.Empty;
        var spaceIdx = trimmed.IndexOf(' ');
        if (spaceIdx <= 0)
            return (trimmed, string.Empty);

        return (trimmed[..spaceIdx], trimmed[(spaceIdx + 1)..].Trim());
    }

    private static string NormalizeEgyptPhone(string rawPhone)
    {
        var cleaned = Regex.Replace(rawPhone.Trim(), @"[\s\-()]", "");

        // Edit Profile UI displays "+20 | 1012345678", so clients may submit the 10-digit national mobile part
        if (Regex.IsMatch(cleaned, @"^1[0125]\d{8}$"))
        {
            cleaned = "+20" + cleaned;
        }

        var (type, normalized) = IdentifierHelper.Parse(cleaned);
        if (type != IdentifierType.Phone)
            throw new ArgumentException("Please enter a valid Egyptian phone number.");

        return normalized;
    }

    private static async Task<bool> HasValidImageSignatureAsync(Stream stream, string extension)
    {
        var header = new byte[12];
        var read = await stream.ReadAsync(header.AsMemory(0, header.Length));
        if (read < 4)
            return false;

        if (extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) || extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase))
        {
            return header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        }

        if (extension.Equals(".png", StringComparison.OrdinalIgnoreCase))
        {
            return read >= 8
                && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47
                && header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A;
        }

        if (extension.Equals(".webp", StringComparison.OrdinalIgnoreCase))
        {
            return read >= 12
                && header[0] == 'R' && header[1] == 'I' && header[2] == 'F' && header[3] == 'F'
                && header[8] == 'W' && header[9] == 'E' && header[10] == 'B' && header[11] == 'P';
        }

        return false;
    }

    private static void DeleteLocalAvatarIfPresent(string webRoot, string? existingUrl)
    {
        if (string.IsNullOrWhiteSpace(existingUrl) || !existingUrl.StartsWith("/uploads/avatars/", StringComparison.OrdinalIgnoreCase))
            return;

        var fileName = Path.GetFileName(existingUrl);
        if (string.IsNullOrWhiteSpace(fileName))
            return;

        var fullPath = Path.Combine(webRoot, "uploads", "avatars", fileName);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }

    private static double CalculateHaversineKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double EarthRadiusKm = 6371.0;
        var dLat = DegreesToRadians(lat2 - lat1);
        var dLon = DegreesToRadians(lon2 - lon1);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
            + Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2))
            * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return EarthRadiusKm * c;
    }

    private static double DegreesToRadians(double degrees) => degrees * (Math.PI / 180.0);
}
