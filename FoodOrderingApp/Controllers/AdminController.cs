using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FoodOrderingApp.Models;
using FoodOrderingApp.Services;

namespace FoodOrderingApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AdminService _adminService;
        private readonly OrderService _orderService;
        private readonly IWebHostEnvironment _environment;

        public AdminController(AdminService adminService, OrderService orderService, IWebHostEnvironment environment)
        {
            _adminService = adminService;
            _orderService = orderService;
            _environment = environment;
        }

        /// <summary>
        /// Admin dashboard with stats.
        /// </summary>
        public async Task<IActionResult> Dashboard()
        {
            var stats = await _adminService.GetDashboardStatsAsync();
            ViewBag.TotalOrders = stats.TotalOrders;
            ViewBag.TotalRevenue = stats.TotalRevenue;
            ViewBag.TotalUsers = stats.TotalUsers;
            ViewBag.TotalFoods = stats.TotalFoods;

            var recentOrders = await _orderService.GetAllOrdersAsync();
            ViewBag.RecentOrders = recentOrders.Take(5).ToList();

            return View();
        }

        /// <summary>
        /// List all foods for management.
        /// </summary>
        public async Task<IActionResult> Foods()
        {
            var foods = await _adminService.GetAllFoodsAsync();
            ViewBag.Categories = await _adminService.GetCategoriesAsync();
            return View(foods);
        }

        /// <summary>
        /// Show add food form.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> AddFood()
        {
            ViewBag.Categories = await _adminService.GetCategoriesAsync();
            return View("FoodForm", new FoodItem());
        }

        /// <summary>
        /// Show edit food form.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> EditFood(int id)
        {
            var food = await _adminService.GetFoodByIdAsync(id);
            if (food == null)
                return NotFound();

            ViewBag.Categories = await _adminService.GetCategoriesAsync();
            return View("FoodForm", food);
        }

        /// <summary>
        /// Save food (add or update).
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveFood(FoodItem food, IFormFile? imageFile)
        {
            // Remove navigation property validation
            ModelState.Remove("Category");

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _adminService.GetCategoriesAsync();
                return View("FoodForm", food);
            }

            // Handle image upload
            if (imageFile != null && imageFile.Length > 0)
            {
                var uploadsDir = Path.Combine(_environment.WebRootPath, "images", "food");
                Directory.CreateDirectory(uploadsDir);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                var filePath = Path.Combine(uploadsDir, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                food.ImageUrl = "/images/food/" + fileName;
            }

            if (food.Id == 0)
            {
                await _adminService.AddFoodAsync(food);
            }
            else
            {
                // Keep existing image if no new image uploaded
                if (imageFile == null || imageFile.Length == 0)
                {
                    var existing = await _adminService.GetFoodByIdAsync(food.Id);
                    if (existing != null)
                        food.ImageUrl = existing.ImageUrl;
                }
                await _adminService.UpdateFoodAsync(food);
            }

            return RedirectToAction("Foods");
        }

        /// <summary>
        /// Delete a food item.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFood(int id)
        {
            await _adminService.DeleteFoodAsync(id);
            return RedirectToAction("Foods");
        }

        /// <summary>
        /// List all orders for admin.
        /// </summary>
        public async Task<IActionResult> Orders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return View(orders);
        }

        /// <summary>
        /// Update order status (AJAX).
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, string status)
        {
            await _orderService.UpdateOrderStatusAsync(orderId, status);
            return Json(new { success = true });
        }
    }
}
