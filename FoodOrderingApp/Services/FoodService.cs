using FoodOrderingApp.Data;
using FoodOrderingApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodOrderingApp.Services
{
    public class FoodService
    {
        private readonly ApplicationDbContext _context;

        public FoodService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all available food items with their categories.
        /// </summary>
        public async Task<List<FoodItem>> GetAllFoodsAsync()
        {
            return await _context.FoodItems
                .Include(f => f.Category)
                .Where(f => f.IsAvailable)
                .ToListAsync();
        }

        /// <summary>
        /// Get food items filtered by category.
        /// </summary>
        public async Task<List<FoodItem>> GetFoodsByCategoryAsync(int categoryId)
        {
            return await _context.FoodItems
                .Include(f => f.Category)
                .Where(f => f.CategoryId == categoryId && f.IsAvailable)
                .ToListAsync();
        }

        /// <summary>
        /// Search food items by name (case-insensitive).
        /// </summary>
        public async Task<List<FoodItem>> SearchFoodsAsync(string query)
        {
            return await _context.FoodItems
                .Include(f => f.Category)
                .Where(f => f.IsAvailable && f.Name.ToLower().Contains(query.ToLower()))
                .ToListAsync();
        }

        /// <summary>
        /// Get a single food item by ID.
        /// </summary>
        public async Task<FoodItem?> GetFoodByIdAsync(int id)
        {
            return await _context.FoodItems
                .Include(f => f.Category)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        /// <summary>
        /// Get all categories for the category filter.
        /// </summary>
        public async Task<List<Category>> GetCategoriesAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        /// <summary>
        /// Get featured (highest rated) food items for homepage.
        /// </summary>
        public async Task<List<FoodItem>> GetFeaturedFoodsAsync(int count = 6)
        {
            return await _context.FoodItems
                .Include(f => f.Category)
                .Where(f => f.IsAvailable)
                .OrderByDescending(f => f.Rating)
                .Take(count)
                .ToListAsync();
        }
    }
}
