using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FoodOrderingApp.Services;
using FoodOrderingApp.ViewModels;
using System.Security.Claims;

namespace FoodOrderingApp.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly CartService _cartService;

        public CartController(CartService cartService)
        {
            _cartService = cartService;
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        /// <summary>
        /// Display the shopping cart.
        /// </summary>
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            var items = await _cartService.GetCartItemsAsync(userId);
            var total = await _cartService.GetCartTotalAsync(userId);

            var viewModel = new CartViewModel
            {
                Items = items,
                TotalPrice = total,
                TotalItems = items.Sum(i => i.Quantity)
            };

            return View(viewModel);
        }

        /// <summary>
        /// Add item to cart (AJAX endpoint).
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Add(int foodItemId, int quantity = 1)
        {
            var userId = GetUserId();
            await _cartService.AddToCartAsync(userId, foodItemId, quantity);
            var count = await _cartService.GetCartCountAsync(userId);

            return Json(new { success = true, cartCount = count });
        }

        /// <summary>
        /// Remove item from cart (AJAX endpoint).
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Remove(int foodItemId)
        {
            var userId = GetUserId();
            await _cartService.RemoveFromCartAsync(userId, foodItemId);
            var count = await _cartService.GetCartCountAsync(userId);
            var total = await _cartService.GetCartTotalAsync(userId);

            return Json(new { success = true, cartCount = count, cartTotal = total });
        }

        /// <summary>
        /// Update item quantity (AJAX endpoint).
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int foodItemId, int quantity)
        {
            var userId = GetUserId();
            await _cartService.UpdateQuantityAsync(userId, foodItemId, quantity);
            var count = await _cartService.GetCartCountAsync(userId);
            var total = await _cartService.GetCartTotalAsync(userId);

            return Json(new { success = true, cartCount = count, cartTotal = total });
        }

        /// <summary>
        /// Get cart count (for badge updates).
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetCount()
        {
            var userId = GetUserId();
            var count = await _cartService.GetCartCountAsync(userId);
            return Json(new { cartCount = count });
        }
    }
}
