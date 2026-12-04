namespace Car_House.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime TrancactionDate { get; set; } 
        public string Type { get; set; } = null!;
        public string Purpose { get; set; } = null!;
        public int SessionID { get; set; }
        public ParkingSession ParkingSession { get; set; } = null!;


    }
    
}
