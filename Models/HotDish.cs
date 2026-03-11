namespace RestaurantAPI.Models
{
    public class HotDish : Product
    {
        public string? MeatType { get; set; }
        public bool IsDough { get; set; }
        public bool IsSpicy { get; set; }
        public bool IsClayPot { get; set; }
    }
}