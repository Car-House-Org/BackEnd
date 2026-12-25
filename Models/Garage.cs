using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Car_House.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Models;

[Index(nameof(ApprovalStatus), nameof(OperationalStatus), nameof(Latitude), nameof(Longitude))]
public class Garage
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid OwnerId { get; set; }

    [ForeignKey(nameof(OwnerId))]
    [InverseProperty(nameof(GarageOwner.Garages))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public GarageOwner Owner { get; set; } = null!;

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Required]
    [MaxLength(300)]
    public string Address { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(2048)]
    public string? PhotoUrl { get; set; }

    [Precision(9, 6)]
    public decimal Latitude { get; set; }

    [Precision(9, 6)]
    public decimal Longitude { get; set; }

    [Required]
    [MaxLength(64)]
    public string TimeZoneId { get; set; } = "Africa/Cairo";

    public int TotalCapacity { get; set; }
    public int OccupiedCount { get; set; }
    public int GracePeriodMinutes { get; set; } = 15;
    public int ExitGracePeriodMinutes { get; set; } = 15;
    public int MaxGraceExtensionMinutes { get; set; } = 45;

    public GarageApprovalStatus ApprovalStatus { get; set; } = GarageApprovalStatus.Pending;

    public Guid? ReviewedByUserId { get; set; }

    [ForeignKey(nameof(ReviewedByUserId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public AppUser? ReviewedByUser { get; set; }

    public DateTime? ReviewedAtUtc { get; set; }

    [MaxLength(500)]
    public string? RejectionReason { get; set; }

    public GarageOperationalStatus OperationalStatus { get; set; } = GarageOperationalStatus.Open;

    [Precision(3, 2)]
    public decimal? AverageRating { get; set; }

    public int ReviewCount { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public ICollection<PricingRule> PricingRules { get; set; } = new List<PricingRule>();
    public ICollection<GarageOperatingHours> OperatingHours { get; set; } = new List<GarageOperatingHours>();
    public ICollection<GarageFloor> Floors { get; set; } = new List<GarageFloor>();
    public ICollection<GarageFacility> GarageFacilities { get; set; } = new List<GarageFacility>();
    public ICollection<CustomerFavoriteGarage> FavoritedByCustomers { get; set; } = new List<CustomerFavoriteGarage>();
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    public ICollection<ParkingSession> ParkingSessions { get; set; } = new List<ParkingSession>();
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
