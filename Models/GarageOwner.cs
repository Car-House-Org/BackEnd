using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Models;

[Index(nameof(UserId), IsUnique = true)]
public class GarageOwner
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid UserId { get; set; } // Unique FK -> AppUser.Id

    [ForeignKey(nameof(UserId))]
    [InverseProperty(nameof(AppUser.GarageOwnerProfile))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public AppUser User { get; set; } = null!;

    [MaxLength(150)]
    public string? BusinessName { get; set; }

    public bool IsVerified { get; set; }

    // TODO (Feature 2 - Garages): Uncomment when implementing Garage
    // public ICollection<Garage> Garages { get; set; } = new List<Garage>();
}
