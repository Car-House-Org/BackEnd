namespace Car_House.Models
{
    public class AuditLog
    {
        public int LogID { get; set; }
        public string ActorType { get; set; } = "System";
        public string ChangeLog { get; set; } = null!;
        public DateTime TimeStamp { get; set; }
        public int GarageID { get; set; }
        public Garage Garage { get; set; } = null!;
        public int? StaffID { get; set; }
        public GarageStaff? Staff { get; set; }
    }
}
