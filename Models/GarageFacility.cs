using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Models;

[PrimaryKey(nameof(GarageId), nameof(FacilityId))]
public class GarageFacility
{
    public Guid GarageId { get; set; }

    [ForeignKey(nameof(GarageId))]
    [InverseProperty(nameof(Garage.GarageFacilities))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Garage Garage { get; set; } = null!;

    public Guid FacilityId { get; set; }

    [ForeignKey(nameof(FacilityId))]
    [InverseProperty(nameof(Facility.GarageFacilities))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Facility Facility { get; set; } = null!;
}
