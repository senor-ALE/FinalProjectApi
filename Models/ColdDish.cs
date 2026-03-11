namespace RestaurantAPI.Models
{
    public class ColdDish : Product
    {
        public bool HasWalnut { get; set; }
        public bool HasCheese { get; set; }
        public bool IsVegetarian { get; set; }
        public bool IsSalad { get; set; }
    }
}