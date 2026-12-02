// TODO (Feature 4 - Reservations): Uncomment this model, Customer.Reservations,
// and DbSet<Reservation> in AppDbContext.cs when starting Feature 4.
// Full specification: Docs/DOMAIN_MODELS.md

/*
namespace Car_House.Models;

public class Reservation
{
    public Guid Id { get; set; }
    public string ReferenceCode { get; set; } = string.Empty;

    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public Guid GarageId { get; set; }
    public Garage Garage { get; set; } = null!;

    public Guid VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;

    public string ExpectedPlateNormalized { get; set; } = string.Empty;
    public DateTime ScheduledStartUtc { get; set; }
    public int? ExpectedDurationMinutes { get; set; }
    public DateTime? ExpectedEndUtc { get; set; }
    public DateTime CapacityHoldEndUtc { get; set; }
    public DateTime GracePeriodEndsUtc { get; set; }
    public DateTime? PaymentDueAtUtc { get; set; }

    public string PricingSnapshotJson { get; set; } = string.Empty;
    public decimal RequiredDepositAmount { get; set; }
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
*/
