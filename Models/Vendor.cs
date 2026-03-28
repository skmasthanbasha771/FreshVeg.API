using System.ComponentModel.DataAnnotations;

namespace FreshVeg.API.Models
{
    public class Vendor
    {
        [Key]
        public int VendorId { get; set; }
        public int UserId { get; set; }
        public string ShopName { get; set; }
        public bool IsApproved { get; set; } = false;

        public User User { get; set; }
        public string VendorName { get; internal set; }

        public ICollection<Vegetable> Vegetables { get; set; }
    }
}
