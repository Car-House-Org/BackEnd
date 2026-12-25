using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Car_House.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Models;

[Index(nameof(GarageId), nameof(ActualEntryUtc), nameof(Status))]
[Index(nameof(CustomerId), nameof(Status), nameof(ActualEntryUtc))]
public class ParkingSession
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid GarageId { get; set; }

    [ForeignKey(nameof(GarageId))]
    [InverseProperty(nameof(Garage.ParkingSessions))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Garage Garage { get; set; } = null!;

    public Guid? ReservationId { get; set; } // NULL for walk-in sessions

    [ForeignKey(nameof(ReservationId))]
    [InverseProperty(nameof(Models.Reservation.ParkingSession))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Reservation? Reservation { get; set; }

    public Guid? CustomerId { get; set; } // NULL for anonymous walk-in sessions

    [ForeignKey(nameof(CustomerId))]
    [InverseProperty(nameof(Models.Customer.ParkingSessions))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Customer? Customer { get; set; }

    public Guid? VehicleId { get; set; } // NULL for anonymous walk-in sessions

    [ForeignKey(nameof(VehicleId))]
    [InverseProperty(nameof(Models.Vehicle.ParkingSessions))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Vehicle? Vehicle { get; set; }

    [Required]
    public Guid PricingRuleId { get; set; }

    [ForeignKey(nameof(PricingRuleId))]
    [InverseProperty(nameof(Models.PricingRule.ParkingSessions))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public PricingRule PricingRule { get; set; } = null!;

    public Guid? FloorId { get; set; }

    [ForeignKey(nameof(FloorId))]
    [InverseProperty(nameof(GarageFloor.ParkingSessions))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public GarageFloor? Floor { get; set; }

    [MaxLength(20)]
    public string? PlateNormalized { get; set; }

    [MaxLength(32)]
    public string? RawCapturedPlate { get; set; }

    public IdentificationSource EntrySource { get; set; } = IdentificationSource.Anpr;
    public IdentificationSource? ExitSource { get; set; }

    public DateTime ActualEntryUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ActualExitUtc { get; set; }
    public DateTime? ExpectedEndUtc { get; set; }
    public int? ExtensionMinutes { get; set; }

    public DateTime? SettledAtUtc { get; set; }
    public DateTime? ExitAuthorizedUntilUtc { get; set; }

    public int? BilledMinutes { get; set; }

    [Required]
    public string PricingSnapshotJson { get; set; } = string.Empty;

    [Required]
    [MaxLength(3)]
    public string Currency { get; set; } = "EGP";

    [Precision(10, 2)]
    public decimal? CalculatedFee { get; set; }

    [Precision(10, 2)]
    public decimal DepositCredited { get; set; }

    [Precision(10, 2)]
    public decimal TotalPaidAmount { get; set; }

    [Precision(10, 2)]
    public decimal? BalanceDue { get; set; }

    public ParkingSessionStatus Status { get; set; } = ParkingSessionStatus.Active;

    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    [InverseProperty(nameof(Models.Review.ParkingSession))]
    public Review? Review { get; set; }

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
