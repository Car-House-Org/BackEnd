// TODO (Feature 8/9 - Reviews): Uncomment this model, Customer.Reviews,
// and DbSet<Review> in AppDbContext.cs when ParkingSession & Reviews are implemented.
// Full specification: Docs/DOMAIN_MODELS.md

/*
namespace Car_House.Models;

public class Review
{
    public Guid Id { get; set; }
    public Guid GarageId { get; set; }
    public Garage Garage { get; set; } = null!;

    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public Guid ParkingSessionId { get; set; }
    public byte Rating { get; set; } // 1..5
    public string? Comment { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
}
*/
