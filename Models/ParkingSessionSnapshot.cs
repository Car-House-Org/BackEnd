namespace Car_House.Models
{
    public class ParkingSessionSnapshot
    {
        public int SnapshotID { get; set; }
        public int SessionID { get; set; }
        public ParkingSession Session { get; set; } = null!;
        public decimal ReservedHourlyRate { get; set; }
        public decimal ReservedPartialHourRate { get; set; }
        public decimal ReservedDailyRate { get; set; }
        public decimal ReservedDepositAmount { get; set; }
        public DateTime GraceEndTime { get; set; }
    }
}
