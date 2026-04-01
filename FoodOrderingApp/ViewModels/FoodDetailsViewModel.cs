using FoodOrderingApp.Models;

namespace FoodOrderingApp.ViewModels
{
    public class FoodDetailsViewModel
    {
        public FoodItem Food { get; set; } = null!;
        public List<FoodItem> RelatedFoods { get; set; } = new();
    }
}
