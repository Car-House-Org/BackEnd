using System.ComponentModel.DataAnnotations;

namespace Car_House.DTOs;

public class ChangePasswordDto
{
    // Required when account already has a password; optional when Google-only user sets a password for the first time
    public string? CurrentPassword { get; set; }

    [Required]
    [MinLength(8)]
    public string NewPassword { get; set; } = string.Empty;

    [Required]
    [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}
