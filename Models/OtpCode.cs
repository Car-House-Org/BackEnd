using System.ComponentModel.DataAnnotations;
using Car_House.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Models;

[Index(nameof(PhoneNumber), nameof(CreatedAtUtc))]
public class OtpCode
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string PhoneNumber { get; set; } = string.Empty; // Normalized E.164 (e.g., +201XXXXXXXXX)

    [Required]
    [MaxLength(128)]
    public string CodeHash { get; set; } = string.Empty; // Hashed 6-digit OTP code

    public OtpPurpose Purpose { get; set; } = OtpPurpose.LoginOrRegister;
    public int AttemptCount { get; set; }

    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? ConsumedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
