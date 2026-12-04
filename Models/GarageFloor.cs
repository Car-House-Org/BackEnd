namespace Car_House.Models
{
    public class GarageFloor
    {
        public int FloorNumber { get; set; }
        public int GarageId { get; set; }
        public Garage Garage { get; set; } = null!;
        public int FloorCapacity { get; set; }

    }
    
}
