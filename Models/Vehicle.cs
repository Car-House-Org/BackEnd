using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Car_House.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Models;

public class Vehicle
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid CustomerId { get; set; }

    [ForeignKey(nameof(CustomerId))]
    [InverseProperty(nameof(Customer.Vehicles))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Customer Customer { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    public string PlateNormalized { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    public string PlateDisplay { get; set; } = string.Empty;

    [MaxLength(60)]
    public string? Make { get; set; }

    [MaxLength(120)]
    public string? Model { get; set; }

    [MaxLength(40)]
    public string? Color { get; set; }

    public VehicleBodyType BodyType { get; set; } = VehicleBodyType.Sedan;

    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
    public DateTime? DeactivatedAtUtc { get; set; }

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    public ICollection<ParkingSession> ParkingSessions { get; set; } = new List<ParkingSession>();
}
