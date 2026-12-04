namespace Car_House.Models
{
    public class Facility
    {
        public int FacilityId { get; set; }
        public string FacilityName { get; set; } = null!;
        public ICollection<FacilitiesInGarage> FacilitiesInGarages { get; set; } = new List<FacilitiesInGarage>(); 


    }
}
