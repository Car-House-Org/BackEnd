using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Models;

[Index(nameof(Name), IsUnique = true)]
public class Facility
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(60)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? IconKey { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<GarageFacility> GarageFacilities { get; set; } = new List<GarageFacility>();
}
