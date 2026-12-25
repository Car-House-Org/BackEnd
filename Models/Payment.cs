using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Car_House.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Models;

[Index(nameof(IdempotencyKey), IsUnique = true)]
[Index(nameof(GarageId), nameof(Status), nameof(ConfirmedAtUtc))]
public class Payment
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid GarageId { get; set; }

    [ForeignKey(nameof(GarageId))]
    [InverseProperty(nameof(Garage.Payments))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Garage Garage { get; set; } = null!;

    public Guid? ReservationId { get; set; }

    [ForeignKey(nameof(ReservationId))]
    [InverseProperty(nameof(Models.Reservation.Payments))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Reservation? Reservation { get; set; }

    public Guid? ParkingSessionId { get; set; }

    [ForeignKey(nameof(ParkingSessionId))]
    [InverseProperty(nameof(Models.ParkingSession.Payments))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public ParkingSession? ParkingSession { get; set; }

    public Guid? CustomerId { get; set; } // NULL for anonymous walk-in

    [ForeignKey(nameof(CustomerId))]
    [InverseProperty(nameof(Models.Customer.Payments))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Customer? Customer { get; set; }

    public Guid? SavedPaymentMethodId { get; set; }

    [ForeignKey(nameof(SavedPaymentMethodId))]
    [InverseProperty(nameof(Models.SavedPaymentMethod.Payments))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public SavedPaymentMethod? SavedPaymentMethod { get; set; }

    public Guid? OriginalPaymentId { get; set; } // Populated when Purpose = Refund

    [ForeignKey(nameof(OriginalPaymentId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Payment? OriginalPayment { get; set; }

    public Guid? RecordedByUserId { get; set; } // Populated when Channel = OnSite

    [ForeignKey(nameof(RecordedByUserId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public AppUser? RecordedByUser { get; set; }

    public PaymentPurpose Purpose { get; set; }
    public PaymentChannel Channel { get; set; } = PaymentChannel.Online;
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Card;

    [MaxLength(30)]
    public string? CardBrand { get; set; } // Snapshot for receipts & failed-payment screens (e.g., "Visa")

    [MaxLength(4)]
    public string? CardLast4 { get; set; } // Snapshot (e.g., "4582")

    [MaxLength(50)]
    public string? ProviderName { get; set; }

    [MaxLength(128)]
    public string? ProviderTransactionId { get; set; }

    [Required]
    [MaxLength(100)]
    public string IdempotencyKey { get; set; } = string.Empty;

    [Precision(10, 2)]
    public decimal Amount { get; set; }

    [Required]
    [MaxLength(3)]
    public string Currency { get; set; } = "EGP";

    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    [MaxLength(300)]
    public string? FailureReason { get; set; } // e.g., "Insufficient funds"

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ConfirmedAtUtc { get; set; }
}
