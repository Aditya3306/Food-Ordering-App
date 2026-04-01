using FoodOrderingApp.Data;
using FoodOrderingApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodOrderingApp.Services
{
    public class AdminService
    {
        private readonly ApplicationDbContext _context;

        public AdminService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get dashboard statistics.
        /// </summary>
        public async Task<(int TotalOrders, decimal TotalRevenue, int TotalUsers, int TotalFoods)> GetDashboardStatsAsync()
        {
            var totalOrders = await _context.Orders.CountAsync();
            var totalRevenue = await _context.Orders.SumAsync(o => o.TotalAmount);
            var totalUsers = await _context.Users.CountAsync(u => u.Role == "Customer");
            var totalFoods = await _context.FoodItems.CountAsync();

            return (totalOrders, totalRevenue, totalUsers, totalFoods);
        }

        /// <summary>
        /// Get all food items (including unavailable) for admin management.
        /// </summary>
        public async Task<List<FoodItem>> GetAllFoodsAsync()
        {
            return await _context.FoodItems
                .Include(f => f.Category)
                .OrderBy(f => f.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Add a new food item.
        /// </summary>
        public async Task<FoodItem> AddFoodAsync(FoodItem food)
        {
            _context.FoodItems.Add(food);
            await _context.SaveChangesAsync();
            return food;
        }

        /// <summary>
        /// Update an existing food item.
        /// </summary>
        public async Task UpdateFoodAsync(FoodItem food)
        {
            _context.FoodItems.Update(food);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Delete a food item.
        /// </summary>
        public async Task DeleteFoodAsync(int id)
        {
            var food = await _context.FoodItems.FindAsync(id);
            if (food != null)
            {
                _context.FoodItems.Remove(food);
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Get a food item by ID for editing.
        /// </summary>
        public async Task<FoodItem?> GetFoodByIdAsync(int id)
        {
            return await _context.FoodItems
                .AsNoTracking()
                .Include(f => f.Category)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        /// <summary>
        /// Get all categories.
        /// </summary>
        public async Task<List<Category>> GetCategoriesAsync()
        {
            return await _context.Categories.ToListAsync();
        }
    }
}
