using System.Security.Claims;
using Car_House.DTOs;
using Car_House.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Car_House.Controllers;

[Authorize]
[Route("api/profile")]
[ApiController]
public class ProfileController : ControllerBase
{
    private readonly IProfileService profileService;

    public ProfileController(IProfileService profileService)
    {
        this.profileService = profileService;
    }

    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { error = "Invalid user token." });

        try
        {
            var profile = await profileService.GetProfileAsync(userId);
            return Ok(profile);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { error = "Invalid user token." });

        try
        {
            var profile = await profileService.UpdateProfileAsync(userId, dto);
            return Ok(profile);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    [HttpPost("picture")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadProfilePicture([FromForm] UploadProfilePictureDto dto)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { error = "Invalid user token." });

        try
        {
            var profile = await profileService.UploadProfilePictureAsync(userId, dto.File);
            return Ok(profile);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    [HttpDelete("picture")]
    public async Task<IActionResult> DeleteProfilePicture()
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { error = "Invalid user token." });

        try
        {
            var profile = await profileService.DeleteProfilePictureAsync(userId);
            return Ok(profile);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    [HttpPatch("preferences")]
    public async Task<IActionResult> UpdatePreferences([FromBody] UpdatePreferencesDto dto)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { error = "Invalid user token." });

        try
        {
            var profile = await profileService.UpdatePreferencesAsync(userId, dto);
            return Ok(profile);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { error = "Invalid user token." });

        try
        {
            await profileService.ChangePasswordAsync(userId, dto);
            return Ok(new { message = "Password updated successfully." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    [HttpGet("favorite-garages")]
    public async Task<IActionResult> GetFavoriteGarages([FromQuery] double? lat = null, [FromQuery] double? lng = null)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { error = "Invalid user token." });

        try
        {
            var favorites = await profileService.GetFavoriteGaragesAsync(userId, lat, lng);
            return Ok(favorites);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    [HttpPost("favorite-garages/{garageId:guid}")]
    public async Task<IActionResult> AddFavoriteGarage(Guid garageId)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { error = "Invalid user token." });

        try
        {
            await profileService.AddFavoriteGarageAsync(userId, garageId);
            return Ok(new { message = "Garage added to favorites." });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    [HttpDelete("favorite-garages/{garageId:guid}")]
    public async Task<IActionResult> RemoveFavoriteGarage(Guid garageId)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { error = "Invalid user token." });

        try
        {
            await profileService.RemoveFavoriteGarageAsync(userId, garageId);
            return Ok(new { message = "Garage removed from favorites." });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    [HttpGet("notifications")]
    public async Task<IActionResult> GetNotifications([FromQuery] bool unreadOnly = false)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { error = "Invalid user token." });

        try
        {
            var notifications = await profileService.GetNotificationsAsync(userId, unreadOnly);
            return Ok(notifications);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    [HttpPatch("notifications/{notificationId:guid}/read")]
    public async Task<IActionResult> MarkNotificationAsRead(Guid notificationId)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { error = "Invalid user token." });

        try
        {
            await profileService.MarkNotificationAsReadAsync(userId, notificationId);
            return Ok(new { message = "Notification marked as read." });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    [HttpPatch("notifications/read-all")]
    public async Task<IActionResult> MarkAllNotificationsAsRead()
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { error = "Invalid user token." });

        try
        {
            await profileService.MarkAllNotificationsAsReadAsync(userId);
            return Ok(new { message = "All notifications marked as read." });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    private bool TryGetUserId(out Guid userId)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(claim, out userId);
    }
}
