namespace Car_House.Models
{
    public class FacilitiesInGarage
    {
        public int FacilitiesID { get; set; }
        public Facility Facility { get; set; } = null!; 
        public int GarageId { get; set; }
        public Garage Garage { get; set; } = null!;
    }
}
