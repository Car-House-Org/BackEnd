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

    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    public ICollection<ParkingSession> ParkingSessions { get; set; } = new List<ParkingSession>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<SavedPaymentMethod> SavedPaymentMethods { get; set; } = new List<SavedPaymentMethod>();
    public ICollection<CustomerFavoriteGarage> FavoriteGarages { get; set; } = new List<CustomerFavoriteGarage>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
