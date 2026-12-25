using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Car_House.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Models;

[Index(nameof(ReferenceCode), IsUnique = true)]
[Index(nameof(CustomerId), nameof(Status), nameof(ScheduledStartUtc))]
[Index(nameof(GarageId), nameof(Status), nameof(ScheduledStartUtc), nameof(CapacityHoldEndUtc))]
[Index(nameof(Status), nameof(GracePeriodEndsUtc))]
public class Reservation
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(24)]
    public string ReferenceCode { get; set; } = string.Empty;

    [Required]
    public Guid CustomerId { get; set; }

    [ForeignKey(nameof(CustomerId))]
    [InverseProperty(nameof(Customer.Reservations))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Customer Customer { get; set; } = null!;

    [Required]
    public Guid GarageId { get; set; }

    [ForeignKey(nameof(GarageId))]
    [InverseProperty(nameof(Garage.Reservations))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Garage Garage { get; set; } = null!;

    [Required]
    public Guid VehicleId { get; set; }

    [ForeignKey(nameof(VehicleId))]
    [InverseProperty(nameof(Vehicle.Reservations))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Vehicle Vehicle { get; set; } = null!;

    [Required]
    public Guid PricingRuleId { get; set; }

    [ForeignKey(nameof(PricingRuleId))]
    [InverseProperty(nameof(Models.PricingRule.Reservations))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public PricingRule PricingRule { get; set; } = null!;

    public Guid? PreferredFloorId { get; set; } // NULL means "Any Floor"

    [ForeignKey(nameof(PreferredFloorId))]
    [InverseProperty(nameof(GarageFloor.Reservations))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public GarageFloor? PreferredFloor { get; set; }

    [Required]
    [MaxLength(20)]
    public string ExpectedPlateNormalized { get; set; } = string.Empty;

    public ReservationType ReservationType { get; set; } = ReservationType.OpenEnded;

    public DateTime ScheduledStartUtc { get; set; }
    public int? ExpectedDurationMinutes { get; set; }
    public DateTime? ExpectedEndUtc { get; set; }
    public DateTime CapacityHoldEndUtc { get; set; }
    public DateTime GracePeriodEndsUtc { get; set; }

    // One-time grace period extension ("Extend Grace Period: +15 / +30 / +45 min — once per booking")
    public int GraceExtensionMinutes { get; set; }
    public DateTime? GraceExtendedAtUtc { get; set; }

    public DateTime? PaymentDueAtUtc { get; set; }

    [Required]
    public string PricingSnapshotJson { get; set; } = string.Empty;

    [Precision(10, 2)]
    public decimal RequiredDepositAmount { get; set; }

    [Precision(10, 2)]
    public decimal DepositPaidAmount { get; set; }

    [Precision(10, 2)]
    public decimal RefundedAmount { get; set; }

    public DateTime? RefundedAtUtc { get; set; }

    public DepositOutcome DepositOutcome { get; set; } = DepositOutcome.Pending;
    public ReservationStatus Status { get; set; } = ReservationStatus.PendingPayment;

    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ConfirmedAtUtc { get; set; }
    public DateTime? CheckedInAtUtc { get; set; }
    public DateTime? CancelledAtUtc { get; set; }

    public Guid? CancelledByUserId { get; set; }

    [ForeignKey(nameof(CancelledByUserId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public AppUser? CancelledByUser { get; set; }

    [MaxLength(300)]
    public string? CancellationReason { get; set; }

    public DateTime? NoShowAtUtc { get; set; }

    [InverseProperty(nameof(Models.ParkingSession.Reservation))]
    public ParkingSession? ParkingSession { get; set; }

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
