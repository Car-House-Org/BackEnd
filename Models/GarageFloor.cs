using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Models;

[Index(nameof(GarageId), nameof(FloorNumber), IsUnique = true)]
public class GarageFloor
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid GarageId { get; set; }

    [ForeignKey(nameof(GarageId))]
    [InverseProperty(nameof(Garage.Floors))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Garage Garage { get; set; } = null!;

    public int FloorNumber { get; set; }

    [Required]
    [MaxLength(50)]
    public string Label { get; set; } = string.Empty;

    public int? FloorCapacity { get; set; }
    public bool IsMarkedFullByStaff { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    public ICollection<ParkingSession> ParkingSessions { get; set; } = new List<ParkingSession>();
}
