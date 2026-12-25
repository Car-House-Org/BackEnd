using Car_House.DTOs;
using Microsoft.AspNetCore.Http;

namespace Car_House.Interfaces;

public interface IProfileService
{
    Task<ProfileResponseDto> GetProfileAsync(Guid userId);
    Task<ProfileResponseDto> UpdateProfileAsync(Guid userId, UpdateProfileDto dto);
    Task<ProfileResponseDto> UploadProfilePictureAsync(Guid userId, IFormFile file);
    Task<ProfileResponseDto> DeleteProfilePictureAsync(Guid userId);
    Task<ProfileResponseDto> UpdatePreferencesAsync(Guid userId, UpdatePreferencesDto dto);
    Task ChangePasswordAsync(Guid userId, ChangePasswordDto dto);

    Task<IReadOnlyList<FavoriteGarageDto>> GetFavoriteGaragesAsync(Guid userId, double? userLatitude, double? userLongitude);
    Task AddFavoriteGarageAsync(Guid userId, Guid garageId);
    Task RemoveFavoriteGarageAsync(Guid userId, Guid garageId);

    Task<NotificationsResponseDto> GetNotificationsAsync(Guid userId, bool unreadOnly = false);
    Task MarkNotificationAsReadAsync(Guid userId, Guid notificationId);
    Task MarkAllNotificationsAsReadAsync(Guid userId);
}
