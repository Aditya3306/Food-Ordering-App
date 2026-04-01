using System.ComponentModel.DataAnnotations;

namespace FoodOrderingApp.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int FoodItemId { get; set; }

        [Required, Range(1, 100)]
        public int Quantity { get; set; } = 1;

        // Navigation properties
        public User User { get; set; } = null!;
        public FoodItem FoodItem { get; set; } = null!;
    }
}
