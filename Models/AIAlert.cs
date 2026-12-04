namespace Car_House.Models
{
    public class AIAlert
    {
        public int AlertId { get; set; }
        public string AlertType { get; set; } = null!;
        public string? AlertMessage { get; set; }
        public string? LicensePlate { get; set; }
        public DateTime Timestamp { get; set; }
        public bool isResolved { get; set; }
        public decimal? Confidence { get; set; }
        public int GarageId { get; set; }
        public Garage Garage { get; set; } = null!;
        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; } = null!;
    }
}
