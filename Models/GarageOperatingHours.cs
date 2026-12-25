using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Models;

[Index(nameof(GarageId), nameof(DayOfWeek), nameof(IntervalIndex), IsUnique = true)]
public class GarageOperatingHours
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid GarageId { get; set; }

    [ForeignKey(nameof(GarageId))]
    [InverseProperty(nameof(Garage.OperatingHours))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Garage Garage { get; set; } = null!;

    public DayOfWeek DayOfWeek { get; set; }
    public byte IntervalIndex { get; set; } = 1;

    public TimeOnly? OpenTime { get; set; }
    public TimeOnly? CloseTime { get; set; }

    public bool SpansOvernight { get; set; }
    public bool Is24Hours { get; set; }
    public bool IsClosed { get; set; }
}
