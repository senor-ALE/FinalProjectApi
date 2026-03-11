namespace FinalProjectApi.Models.DTOs
{
    public class ProductDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }

        // Hot filters
        public string MeatType { get; set; }
        public bool? IsDough { get; set; }
        public bool? IsSpicy { get; set; }
        public bool? IsClayPot { get; set; }

        // Cold filters
        public bool? HasWalnut { get; set; }
        public bool? HasCheese { get; set; }
        public bool? IsVegetarian { get; set; }
        public bool? IsSalad { get; set; }

        // Dessert filters
        public bool? HasChocolate { get; set; }
        public bool? HasNuts { get; set; }
        public bool? IsColdDessert { get; set; }
        public bool? IsCake { get; set; }
    }
}