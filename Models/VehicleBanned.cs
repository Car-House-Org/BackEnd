namespace Car_House.Models
{
    public class VehicleBanned
    {
        public int BanID { get; set; }
        public string BanReason { get; set; } = null!;
        public string Status { get; set; } = "In Review";
        public string? LicensePlate { get; set; }
        public int? VehicleID { get; set; }
        public Vehicle? Vehicle { get; set; }
        public int GarageID { get; set; }
        public Garage Garage { get; set; } = null!;
        public int BannedBy { get; set; }
        public GarageStaff BannedByStaff { get; set; } = null!;
    }
}
