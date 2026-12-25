using System.ComponentModel.DataAnnotations;
using Car_House.Models.Enums;
using Microsoft.AspNetCore.Identity;

namespace Car_House.Models;

public class AppUser : IdentityUser<Guid>
{
    [Required]
    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(60)]
    public string? FirstName { get; set; }

    [MaxLength(60)]
    public string? LastName { get; set; }

    [ProtectedPersonalData]
    [MaxLength(20)]
    public override string? PhoneNumber { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    [MaxLength(2048)]
    public string? ProfilePictureUrl { get; set; }

    [Required]
    [MaxLength(10)]
    public string PreferredLanguage { get; set; } = "en";

    public bool PrefersDarkMode { get; set; } = true;

    public AccountStatus AccountStatus { get; set; } = AccountStatus.Active;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
    public DateTime? LastLoginAtUtc { get; set; }

    // Optional navigation properties (only populated if user has that profile)
    public Customer? CustomerProfile { get; set; }
    public GarageOwner? GarageOwnerProfile { get; set; }
    public ICollection<Employee> GarageAssignments { get; set; } = new List<Employee>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
