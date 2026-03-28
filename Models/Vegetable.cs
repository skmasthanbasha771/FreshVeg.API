using System.ComponentModel.DataAnnotations;

namespace FreshVeg.API.Models
{
    public class Vegetable
    {
        [Key]
        public int VegetableId { get; set; }
        public int VendorId { get; set; }
        public string Name { get; set; }
        public decimal PricePerKg { get; set; }
        public int Stock { get; set; }

        public Vendor Vendor { get; set; }
    }
}
