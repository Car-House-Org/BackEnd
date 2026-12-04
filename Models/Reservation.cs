using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Models;

[Index(nameof(ReferenceCode), IsUnique = true)]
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
    [MaxLength(20)]
    public string ExpectedPlateNormalized { get; set; } = string.Empty;

    public DateTime ScheduledStartUtc { get; set; }
    public int? ExpectedDurationMinutes { get; set; }
    public DateTime? ExpectedEndUtc { get; set; }
    public DateTime CapacityHoldEndUtc { get; set; }
    public DateTime GracePeriodEndsUtc { get; set; }
    public DateTime? PaymentDueAtUtc { get; set; }

    [Required]
    public string PricingSnapshotJson { get; set; } = string.Empty;

    [Precision(10, 2)]
    public decimal RequiredDepositAmount { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
