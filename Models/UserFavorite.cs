namespace Car_House.Models
{
    public class UserFavorite
    {
        public int CustomerID { get; set; }
        public Customer Customer { get; set; } = null!;
        public int GarageID { get; set; }
        public Garage Garage { get; set; } = null!;
    }
}
