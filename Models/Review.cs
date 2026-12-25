using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Models;

[Index(nameof(ParkingSessionId), IsUnique = true)]
public class Review
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid GarageId { get; set; }

    [ForeignKey(nameof(GarageId))]
    [InverseProperty(nameof(Garage.Reviews))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Garage Garage { get; set; } = null!;

    [Required]
    public Guid CustomerId { get; set; }

    [ForeignKey(nameof(CustomerId))]
    [InverseProperty(nameof(Customer.Reviews))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Customer Customer { get; set; } = null!;

    [Required]
    public Guid ParkingSessionId { get; set; }

    [ForeignKey(nameof(ParkingSessionId))]
    [InverseProperty(nameof(Models.ParkingSession.Review))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public ParkingSession ParkingSession { get; set; } = null!;

    [Range(1, 5)]
    public byte Rating { get; set; } // 1..5

    [MaxLength(250)]
    public string? Tags { get; set; } // Quick feedback chips (e.g., "Fast Smart Gate,Clean & Covered,Fair Price")

    [MaxLength(1000)]
    public string? Comment { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
}
