namespace Car_House.Models
{
    public class UserReview
    {
        public int CustomerID { get; set; }
        public Customer Customer { get; set; } = null!;
        public int GarageID { get; set; }
        public Garage Garage { get; set; } = null!;
        public byte Rating { get; set; }
        public string? Comment { get; set; }
    }
}
