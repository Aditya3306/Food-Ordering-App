using FoodOrderingApp.Data;
using FoodOrderingApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodOrderingApp.Services
{
    public class CartService
    {
        private readonly ApplicationDbContext _context;

        public CartService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all cart items for a user.
        /// </summary>
        public async Task<List<CartItem>> GetCartItemsAsync(int userId)
        {
            return await _context.CartItems
                .Include(c => c.FoodItem)
                .ThenInclude(f => f.Category)
                .Where(c => c.UserId == userId)
                .ToListAsync();
        }

        /// <summary>
        /// Add an item to the cart. If already present, increase quantity.
        /// </summary>
        public async Task AddToCartAsync(int userId, int foodItemId, int quantity = 1)
        {
            var existing = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.FoodItemId == foodItemId);

            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                _context.CartItems.Add(new CartItem
                {
                    UserId = userId,
                    FoodItemId = foodItemId,
                    Quantity = quantity
                });
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Remove an item from the cart.
        /// </summary>
        public async Task RemoveFromCartAsync(int userId, int foodItemId)
        {
            var item = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.FoodItemId == foodItemId);

            if (item != null)
            {
                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Update quantity of a cart item.
        /// </summary>
        public async Task UpdateQuantityAsync(int userId, int foodItemId, int quantity)
        {
            var item = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.FoodItemId == foodItemId);

            if (item != null)
            {
                if (quantity <= 0)
                {
                    _context.CartItems.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Get total price of items in the cart.
        /// </summary>
        public async Task<decimal> GetCartTotalAsync(int userId)
        {
            return await _context.CartItems
                .Include(c => c.FoodItem)
                .Where(c => c.UserId == userId)
                .SumAsync(c => c.FoodItem.Price * c.Quantity);
        }

        /// <summary>
        /// Get total number of items in cart (for the badge).
        /// </summary>
        public async Task<int> GetCartCountAsync(int userId)
        {
            return await _context.CartItems
                .Where(c => c.UserId == userId)
                .SumAsync(c => c.Quantity);
        }

        /// <summary>
        /// Clear all cart items for a user (after placing order).
        /// </summary>
        public async Task ClearCartAsync(int userId)
        {
            var items = await _context.CartItems
                .Where(c => c.UserId == userId)
                .ToListAsync();

            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();
        }
    }
}
