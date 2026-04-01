//using Microsoft.AspNetCore.Mvc;
//using FoodOrderingApp.Services;
//using FoodOrderingApp.ViewModels;

//namespace FoodOrderingApp.Controllers
//{
//    public class FoodController : Controller
//    {
//        private readonly FoodService _foodService;

//        public FoodController(FoodService foodService)
//        {
//            _foodService = foodService;
//        }

//        /// <summary>
//        /// Display the menu with optional category filter, search, and pagination.
//        /// </summary>
//        public async Task<IActionResult> Menu(int? categoryId, string? search, int page = 1)
//        {
//            var categories = await _foodService.GetCategoriesAsync();
//            ViewBag.Categories = categories;
//            ViewBag.SelectedCategory = categoryId;
//            ViewBag.SearchQuery = search;

//            List<FoodOrderingApp.Models.FoodItem> foods;

//            if (!string.IsNullOrEmpty(search))
//            {
//                foods = await _foodService.SearchFoodsAsync(search);
//            }
//            else if (categoryId.HasValue)
//            {
//                foods = await _foodService.GetFoodsByCategoryAsync(categoryId.Value);
//            }
//            else
//            {
//                foods = await _foodService.GetAllFoodsAsync();
//            }

//            int pageSize = 10;
//            int totalItems = foods.Count;
//            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

//            ViewBag.CurrentPage = page;
//            ViewBag.TotalPages = totalPages;

//            var pagedFoods = foods
//                .Skip((page - 1) * pageSize)
//                .Take(pageSize)
//                .ToList();

//            return View(pagedFoods);
//        }

//        /// <summary>
//        /// Display food item details.
//        /// </summary>
//        public async Task<IActionResult> Details(int id)
//        {
//            var food = await _foodService.GetFoodByIdAsync(id);
//            if (food == null)
//                return NotFound();

//            var relatedFoods = await _foodService.GetFoodsByCategoryAsync(food.CategoryId);
//            relatedFoods = relatedFoods.Where(f => f.Id != id).Take(3).ToList();

//            var viewModel = new FoodDetailsViewModel
//            {
//                Food = food,
//                RelatedFoods = relatedFoods
//            };

//            return View(viewModel);
//        }
//    }
//}

using Microsoft.AspNetCore.Mvc;
using FoodOrderingApp.Services;
using FoodOrderingApp.ViewModels;

namespace FoodOrderingApp.Controllers
{
    public class FoodController : Controller
    {
        private readonly FoodService _foodService;

        public FoodController(FoodService foodService)
        {
            _foodService = foodService;
        }

        public async Task<IActionResult> Menu(int? categoryId, string? search, int page = 1)
        {
            var categories = await _foodService.GetCategoriesAsync();
            ViewBag.Categories = categories;
            ViewBag.SelectedCategory = categoryId;
            ViewBag.SearchQuery = search;

            List<FoodOrderingApp.Models.FoodItem> foods;

            if (!string.IsNullOrEmpty(search))
            {
                foods = await _foodService.SearchFoodsAsync(search);
            }
            else if (categoryId.HasValue)
            {
                foods = await _foodService.GetFoodsByCategoryAsync(categoryId.Value);
            }
            else
            {
                foods = await _foodService.GetAllFoodsAsync();
            }

            int pageSize = 12; // ✅ changed from 10 → 12

            int totalItems = foods.Count;
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            var pagedFoods = foods
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return View(pagedFoods);
        }

        public async Task<IActionResult> Details(int id)
        {
            var food = await _foodService.GetFoodByIdAsync(id);
            if (food == null)
                return NotFound();

            var relatedFoods = await _foodService.GetFoodsByCategoryAsync(food.CategoryId);
            relatedFoods = relatedFoods.Where(f => f.Id != id).Take(3).ToList();

            var viewModel = new FoodDetailsViewModel
            {
                Food = food,
                RelatedFoods = relatedFoods
            };

            return View(viewModel);
        }
    }
}