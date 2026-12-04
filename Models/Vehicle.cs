namespace Car_House.Models
{
    public class Vehicle
    {
        public int VehicleId { get; set; }
        public string LicensePlate { get; set; } = null!;
        public string ?Model { get; set; } 
        public string? Color { get; set; } 
        public int userId { get; set; }
        public Customer Customer { get; set; } = null!;

    }
}
