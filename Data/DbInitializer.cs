using RestaurantAPI.Models;

namespace RestaurantAPI.Data
{
    public static class DbInitializer
    {
        public static void Seed(RestaurantContext context)
        {
            context.Database.EnsureCreated();

            if (context.Categories.Any())
                return;

            // ================= CATEGORIES =================
            var hotCategory = new Category { Name = "ცხელი კერძები" };
            var coldCategory = new Category { Name = "ცივი კერძები" };
            var dessertCategory = new Category { Name = "დესერტები" };

            context.Categories.AddRange(hotCategory, coldCategory, dessertCategory);
            context.SaveChanges();

            // ================= HOT DISHES =================
            var hotDishes = new List<HotDish>
            {
                new HotDish { Name="ხინკალი", CategoryId=hotCategory.Id, Price=10, MeatType="beef", IsDough=true, IsSpicy=false, IsClayPot=false },
                new HotDish { Name="ხაჭაპური (იმერული)", CategoryId=hotCategory.Id, Price=8, MeatType="vegetarian", IsDough=true, IsSpicy=false, IsClayPot=false },
                new HotDish { Name="ხაჭაპური (აჭარული)", CategoryId=hotCategory.Id, Price=9, MeatType="vegetarian", IsDough=true, IsSpicy=false, IsClayPot=false },
                new HotDish { Name="ხაჭაპური (მეგრული)", CategoryId=hotCategory.Id, Price=9.5M, MeatType="vegetarian", IsDough=true, IsSpicy=false, IsClayPot=false },
                new HotDish { Name="ოსტრი", CategoryId=hotCategory.Id, Price=12, MeatType="beef", IsDough=false, IsSpicy=true, IsClayPot=false },
                new HotDish { Name="ჩაქაფული", CategoryId=hotCategory.Id, Price=11, MeatType="beef", IsDough=false, IsSpicy=false, IsClayPot=false },
                new HotDish { Name="ჩაშუშული", CategoryId=hotCategory.Id, Price=13, MeatType="beef", IsDough=false, IsSpicy=false, IsClayPot=false },
                new HotDish { Name="შქმერული", CategoryId=hotCategory.Id, Price=10, MeatType="chicken", IsDough=false, IsSpicy=false, IsClayPot=false },
                new HotDish { Name="მწვადი", CategoryId=hotCategory.Id, Price=12, MeatType="pork", IsDough=false, IsSpicy=false, IsClayPot=false },
                new HotDish { Name="ჩიხირთმა", CategoryId=hotCategory.Id, Price=11, MeatType="chicken", IsDough=false, IsSpicy=false, IsClayPot=false },
                new HotDish { Name="კუპატი", CategoryId=hotCategory.Id, Price=10, MeatType="pork", IsDough=false, IsSpicy=false, IsClayPot=false },
                new HotDish { Name="ლობიო ქოთანში", CategoryId=hotCategory.Id, Price=8, MeatType="vegetarian", IsDough=false, IsSpicy=false, IsClayPot=true },
                new HotDish { Name="სოკო სულგუნით", CategoryId=hotCategory.Id, Price=9, MeatType="vegetarian", IsDough=false, IsSpicy=false, IsClayPot=false },
            };
            context.HotDishes.AddRange(hotDishes);

            // ================= COLD DISHES =================
            var coldDishes = new List<ColdDish>
            {
                new ColdDish { Name="ქართული სალათი", CategoryId=coldCategory.Id, IsSalad=true, IsVegetarian=true, HasWalnut=false, HasCheese=false },
                new ColdDish { Name="ნიგვზიანი სალათი", CategoryId=coldCategory.Id, IsSalad=false, IsVegetarian=true, HasWalnut=true, HasCheese=false },
                new ColdDish { Name="ბადრიჯანი ნიგვზით", CategoryId=coldCategory.Id, IsSalad=false, IsVegetarian=true, HasWalnut=true, HasCheese=false },
                new ColdDish { Name="ფხალები", CategoryId=coldCategory.Id, IsSalad=false, IsVegetarian=true, HasWalnut=true, HasCheese=false },
                new ColdDish { Name="საცივი", CategoryId=coldCategory.Id, IsSalad=false, IsVegetarian=false, HasWalnut=true, HasCheese=false },
                new ColdDish { Name="მწნილები", CategoryId=coldCategory.Id, IsSalad=false, IsVegetarian=true, HasWalnut=false, HasCheese=false },
                new ColdDish { Name="ყველები", CategoryId=coldCategory.Id, IsSalad=false, IsVegetarian=true, HasWalnut=false, HasCheese=true },
            };
            context.ColdDishes.AddRange(coldDishes);

            // ================= DESSERTS =================
            var desserts = new List<Dessert>
            {
                new Dessert { Name="გოზინაყი", CategoryId=dessertCategory.Id, HasNuts=true, HasChocolate=false, IsColdDessert=false, IsCake=false },
                new Dessert { Name="ჩურჩხელა", CategoryId=dessertCategory.Id, HasNuts=true, HasChocolate=false, IsColdDessert=false, IsCake=false },
                new Dessert { Name="ნაპოლეონი", CategoryId=dessertCategory.Id, HasNuts=false, HasChocolate=false, IsColdDessert=false, IsCake=true },
                new Dessert { Name="მედოკი", CategoryId=dessertCategory.Id, HasNuts=false, HasChocolate=false, IsColdDessert=false, IsCake=true },
                new Dessert { Name="ტირამისუ", CategoryId=dessertCategory.Id, HasNuts=false, HasChocolate=true, IsColdDessert=false, IsCake=false },
                new Dessert { Name="ეკლერი", CategoryId=dessertCategory.Id, HasNuts=false, HasChocolate=false, IsColdDessert=false, IsCake=false },
                new Dessert { Name="ბაქლავა", CategoryId=dessertCategory.Id, HasNuts=true, HasChocolate=false, IsColdDessert=false, IsCake=false },
                new Dessert { Name="ნაყინი", CategoryId=dessertCategory.Id, HasNuts=false, HasChocolate=false, IsColdDessert=true, IsCake=false },
                new Dessert { Name="პანაკოტა", CategoryId=dessertCategory.Id, HasNuts=false, HasChocolate=false, IsColdDessert=true, IsCake=false },
                new Dessert { Name="შოკოლადის ტორტი", CategoryId=dessertCategory.Id, HasNuts=false, HasChocolate=true, IsColdDessert=false, IsCake=true },
            };
            context.Desserts.AddRange(desserts);

            context.SaveChanges();
        }
    }
}