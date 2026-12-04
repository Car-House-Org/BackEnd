namespace Car_House.Models
{
    public class ParkingSession
    {
        public int SessionID { get; set; }
        public DateTime? ReservedTime { get; set; }
        public int? ReservedDuration { get; set; }
        public int? RequestedFloor { get; set; }
        public int? ExtensionMinutes { get; set; }
        public DateTime? EnterTime { get; set; }
        public DateTime? ExitTime { get; set; }
        public string Status { get; set; } = null!;
        public decimal? TotalFee { get; set; }
        public string Type { get; set; } = "WalkIn";
        public int UserID { get; set; }
        public Customer Customer { get; set; } = null!;
        public int VehicleID { get; set; }
        public Vehicle Vehicle { get; set; } = null!;
        public int GarageID { get; set; }
        public Garage Garage { get; set; } = null!;
        public int? FloorNumber { get; set; }

    }
}
