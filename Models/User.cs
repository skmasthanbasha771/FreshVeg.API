using System.ComponentModel.DataAnnotations;

namespace FreshVeg.API.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; } // Admin, Vendor, Customer
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
