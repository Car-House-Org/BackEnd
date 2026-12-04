using System.Diagnostics.Contracts;
using System.Globalization;

namespace Car_House.Models
{
    public class Garage
    {
        public int GarageId { get; set; }
        //here i put = null! to tell the compiler that this property will never be null, even though it is not initialized in the constructor. This is useful when you are using nullable reference types and want to avoid warnings about uninitialized properties.
        public string GarageName { get; set; } = null!;
        public string? GaragePgoto { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public int AppCapcity { get; set; }
        public int GraceTime { get; set; } = 30;
        public decimal HourlyRate { get; set; }
        public decimal PartialHourRate { get; set; }
        public decimal DepositeAmount { get; set; }
        public TimeOnly OpenTime { get; set; }
        public TimeOnly CloseTime { get; set; }
        public bool IsActive { get; set; }
        public ICollection<FacilitiesInGarage> FacilitiesInGarages { get; set; } = new List<FacilitiesInGarage>();
        public ICollection<GarageFloor> GarageFloors { get; set; } = new List<GarageFloor>();



    }
}
