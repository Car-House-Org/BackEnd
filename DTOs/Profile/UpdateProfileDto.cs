using System.ComponentModel.DataAnnotations;

namespace Car_House.DTOs;

public class UpdateProfileDto
{
    [Required]
    [MaxLength(60)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(60)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? PhoneNumber { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    // Optional if GarageOwner edits business name
    [MaxLength(150)]
    public string? BusinessName { get; set; }
}
