using Microsoft.EntityFrameworkCore.Storage;
using System.Globalization;

namespace Car_House.Models
{
    public class GarageStaff
    {
        public int StaffId { get; set; }
        public string FirstName { get; set; } = null!;
        public string? LastName { get; set; } = "";
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string? JobDescription { get; set; } 
        public bool isAdmin { get; set; } 
        public int GarageId { get; set; }
        public Garage Garage { get; set; } = null!;


    }

}
