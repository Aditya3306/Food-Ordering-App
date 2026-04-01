using FoodOrderingApp.Models;

namespace FoodOrderingApp.ViewModels
{
    public class OrderHistoryViewModel
    {
        public List<Order> Orders { get; set; } = new();
    }
}
