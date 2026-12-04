using System.Security.Cryptography.Pkcs;

namespace Car_House.Models
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string FirstName { get; set; } = null!;
        public string? LastName { get; set; } = "";
        public string Role { get; set; } = "Guest";
        public string? Email { get; set; }
        public string? PasswordHash { get; set; }
        public string? Phone { get; set; }
        public bool IsBanned { get; set; }
        public string? BanReason { get; set; }
        public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();

    }
}
