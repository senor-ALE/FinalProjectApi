namespace RestaurantAPI.Models
{
    public class Dessert : Product
    {
        public bool HasChocolate { get; set; }
        public bool HasNuts { get; set; }
        public bool IsColdDessert { get; set; }
        public bool IsCake { get; set; }
        public bool HasFruit { get; set; }
    }
}