using FoodOrderingApp.Models;
using System.Security.Cryptography;
using System.Text;

namespace FoodOrderingApp.Data
{
    public static class DbInitializer
    {
        public static void Seed(ApplicationDbContext context)
        {
            // Ensure database is created
            context.Database.EnsureCreated();

            // If data already exists, skip seeding
            if (context.Users.Any())
                return;

            // ── Seed Admin User ──────────────────────────────────────
            var admin = new User
            {
                Name = "Admin",
                Email = "admin@foodapp.com",
                Phone = "1234567890",
                PasswordHash = HashPassword("Admin123"),
                Role = "Admin"
            };
            context.Users.Add(admin);
            context.SaveChanges();

            // ── Seed Categories ──────────────────────────────────────
            var categories = new List<Category>
            {
                new Category { Name = "Pizza", Description = "Delicious wood-fired and hand-tossed pizzas" },
                new Category { Name = "Burger", Description = "Juicy gourmet burgers with fresh toppings" },
                new Category { Name = "Pasta", Description = "Authentic Italian pasta dishes" },
                new Category { Name = "Sandwich", Description = "Fresh and hearty sandwiches" },
                new Category { Name = "Cold Drinks", Description = "Refreshing chilled beverages" },
                new Category { Name = "Desserts", Description = "Sweet treats to satisfy your cravings" }
            };
            context.Categories.AddRange(categories);
            context.SaveChanges();

            // ── Seed Food Items ──────────────────────────────────────
            var foods = new List<FoodItem>
            {
                // Pizza
                new FoodItem { Name = "Margherita Pizza", Description = "Classic pizza with fresh mozzarella, tomatoes, and basil on a crispy thin crust", Price = 12.99m, ImageUrl = "/images/food/margherita.jpg", Rating = 4.5, CategoryId = categories[0].Id },
                new FoodItem { Name = "Pepperoni Pizza", Description = "Loaded with spicy pepperoni, melted cheese, and our signature tomato sauce", Price = 14.99m, ImageUrl = "/images/food/pepperoni.jpg", Rating = 4.7, CategoryId = categories[0].Id },
                new FoodItem { Name = "BBQ Chicken Pizza", Description = "Grilled chicken, BBQ sauce, red onions, and cilantro on a golden crust", Price = 15.99m, ImageUrl = "/images/food/bbq-chicken-pizza.jpg", Rating = 4.6, CategoryId = categories[0].Id },

                // Burger
                new FoodItem { Name = "Classic Cheeseburger", Description = "Juicy beef patty with cheddar, lettuce, tomato, and our special sauce", Price = 9.99m, ImageUrl = "/images/food/cheeseburger.jpg", Rating = 4.4, CategoryId = categories[1].Id },
                new FoodItem { Name = "Bacon Burger", Description = "Double beef patty topped with crispy bacon, caramelized onions, and smoky mayo", Price = 12.49m, ImageUrl = "/images/food/bacon-burger.jpg", Rating = 4.8, CategoryId = categories[1].Id },
                new FoodItem { Name = "Veggie Burger", Description = "Plant-based patty with avocado, sprouts, and tangy chipotle aioli", Price = 10.99m, ImageUrl = "/images/food/veggie-burger.jpg", Rating = 4.3, CategoryId = categories[1].Id },

                // Pasta
                new FoodItem { Name = "Spaghetti Bolognese", Description = "Al dente spaghetti smothered in a rich, slow-cooked meat sauce", Price = 13.99m, ImageUrl = "/images/food/spaghetti.jpg", Rating = 4.6, CategoryId = categories[2].Id },
                new FoodItem { Name = "Alfredo Pasta", Description = "Creamy parmesan alfredo sauce with fettuccine and grilled chicken", Price = 14.49m, ImageUrl = "/images/food/alfredo.jpg", Rating = 4.5, CategoryId = categories[2].Id },
                new FoodItem { Name = "Penne Arrabbiata", Description = "Spicy tomato sauce with garlic, chili flakes, and fresh Italian herbs", Price = 11.99m, ImageUrl = "/images/food/penne.jpg", Rating = 4.2, CategoryId = categories[2].Id },

                // Sandwich
                new FoodItem { Name = "Club Sandwich", Description = "Triple-decker with turkey, bacon, lettuce, tomato, and mayo on toasted bread", Price = 8.99m, ImageUrl = "/images/food/club-sandwich.jpg", Rating = 4.4, CategoryId = categories[3].Id },
                new FoodItem { Name = "Grilled Chicken Wrap", Description = "Tender grilled chicken with fresh veggies and ranch dressing in a soft wrap", Price = 9.49m, ImageUrl = "/images/food/chicken-wrap.jpg", Rating = 4.3, CategoryId = categories[3].Id },
                new FoodItem { Name = "Paneer Tikka Sandwich", Description = "Spiced paneer tikka with mint chutney and crunchy onions on ciabatta", Price = 8.49m, ImageUrl = "/images/food/paneer-sandwich.jpg", Rating = 4.5, CategoryId = categories[3].Id },

                // Cold Drinks
                new FoodItem { Name = "Mango Smoothie", Description = "Fresh mango blended with yogurt, honey, and a splash of lime", Price = 5.99m, ImageUrl = "/images/food/mango-smoothie.jpg", Rating = 4.7, CategoryId = categories[4].Id },
                new FoodItem { Name = "Iced Coffee", Description = "Cold-brewed arabica coffee served over ice with creamy oat milk", Price = 4.99m, ImageUrl = "/images/food/iced-coffee.jpg", Rating = 4.5, CategoryId = categories[4].Id },
                new FoodItem { Name = "Fresh Lemonade", Description = "Hand-squeezed lemons with a hint of mint and natural sweetener", Price = 3.99m, ImageUrl = "/images/food/lemonade.jpg", Rating = 4.4, CategoryId = categories[4].Id },

                // Desserts
                new FoodItem { Name = "Chocolate Brownie", Description = "Rich, fudgy chocolate brownie served warm with vanilla ice cream", Price = 6.99m, ImageUrl = "/images/food/brownie.jpg", Rating = 4.8, CategoryId = categories[5].Id },
                new FoodItem { Name = "Cheesecake", Description = "New York style creamy cheesecake with a graham cracker crust and berry compote", Price = 7.99m, ImageUrl = "/images/food/cheesecake.jpg", Rating = 4.6, CategoryId = categories[5].Id },
                new FoodItem { Name = "Tiramisu", Description = "Layers of espresso-soaked ladyfingers and mascarpone cream dusted with cocoa", Price = 8.49m, ImageUrl = "/images/food/tiramisu.jpg", Rating = 4.9, CategoryId = categories[5].Id }
            };
            context.FoodItems.AddRange(foods);
            context.SaveChanges();
        }

        /// <summary>
        /// Simple SHA256 password hashing.
        /// </summary>
        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
