using Microsoft.AspNetCore.Mvc;
using FoodOrderingApp.Services;

namespace FoodOrderingApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly FoodService _foodService;

        public HomeController(FoodService foodService)
        {
            _foodService = foodService;
        }

        public async Task<IActionResult> Index()
        {
            var featuredFoods = await _foodService.GetFeaturedFoodsAsync(6);
            return View(featuredFoods);
        }

        public IActionResult About()
        {
            return View();
        }
    }
}
