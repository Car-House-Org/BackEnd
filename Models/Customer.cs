using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Models;

[Index(nameof(UserId), IsUnique = true)]
public class Customer
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid UserId { get; set; } // Unique FK -> AppUser.Id

    [ForeignKey(nameof(UserId))]
    [InverseProperty(nameof(AppUser.CustomerProfile))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public AppUser User { get; set; } = null!;

    public bool IsBanned { get; set; }

    [MaxLength(255)]
    public string? BanReason { get; set; }

    // TODO (Feature 3 - Vehicles): Uncomment when implementing Vehicle
    // public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();

    // TODO (Feature 4 - Reservations): Uncomment when implementing Reservation
    // public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    // TODO (Feature 8/9 - Reviews): Uncomment when implementing Review
    // public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
