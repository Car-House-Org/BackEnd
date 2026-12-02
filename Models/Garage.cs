// TODO (Feature 2 - Garage Management): Uncomment this model, its navigation properties
// in GarageOwner.cs & Employee.cs, and DbSet<Garage> in AppDbContext.cs when starting Feature 2.
// Full specification: Docs/DOMAIN_MODELS.md

/*
namespace Car_House.Models;

public class Garage
{
    public Guid Id { get; set; }
    public Guid OwnerId { get; set; }
    public GarageOwner Owner { get; set; } = null!;

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Address { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string TimeZoneId { get; set; } = "Africa/Cairo";

    public int TotalCapacity { get; set; }
    public int OccupiedCount { get; set; }
    public int GracePeriodMinutes { get; set; } = 15;

    public decimal? AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
*/
