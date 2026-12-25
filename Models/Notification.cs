using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Car_House.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Models;

[Index(nameof(RecipientUserId), nameof(IsRead), nameof(CreatedAtUtc))]
public class Notification
{
    [Key]
    public Guid Id { get; set; }

    public Guid? RecipientUserId { get; set; } // Nullable when sent to anonymous walk-in via RecipientAddress

    [ForeignKey(nameof(RecipientUserId))]
    [InverseProperty(nameof(AppUser.Notifications))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public AppUser? RecipientUser { get; set; }

    [MaxLength(256)]
    public string? RecipientAddress { get; set; } // Optional email/phone target

    [Required]
    [MaxLength(60)]
    public string Type { get; set; } = string.Empty; // e.g., ReservationConfirmed, GracePeriodExpiring, SessionCompleted

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Message { get; set; } = string.Empty;

    public NotificationChannel Channel { get; set; } = NotificationChannel.InApp;
    public NotificationStatus Status { get; set; } = NotificationStatus.Pending;

    [MaxLength(60)]
    public string? RelatedEntityType { get; set; } // e.g., Reservation, ParkingSession, Payment

    public Guid? RelatedEntityId { get; set; }

    public bool IsRead { get; set; }
    public DateTime? ReadAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? SentAtUtc { get; set; }
}
