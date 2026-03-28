namespace FreshVeg.API.DTOs
{
    public class AddVegetableDto
    {
        public string Name { get; set; }
        public decimal PricePerKg { get; set; }
        public int Stocking {  get; set; }
    }
}
