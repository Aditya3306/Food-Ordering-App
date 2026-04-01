using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FoodOrderingApp.Services;
using FoodOrderingApp.ViewModels;
using System.Security.Claims;

namespace FoodOrderingApp.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly OrderService _orderService;
        private readonly CartService _cartService;

        public OrderController(OrderService orderService, CartService cartService)
        {
            _orderService = orderService;
            _cartService = cartService;
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        /// <summary>
        /// Display the checkout page with order summary.
        /// </summary>
        public async Task<IActionResult> Checkout()
        {
            var userId = GetUserId();
            var cartItems = await _cartService.GetCartItemsAsync(userId);

            if (!cartItems.Any())
                return RedirectToAction("Index", "Cart");

            var subtotal = await _cartService.GetCartTotalAsync(userId);
            var pastOrders = await _orderService.GetUserOrdersAsync(userId);
            var isFirstOrder = !pastOrders.Any();
            var gst = subtotal * 0.05m;
            var discount = isFirstOrder ? subtotal * 0.20m : 0;
            
            var viewModel = new CheckoutViewModel
            {
                CartItems = cartItems,
                Subtotal = subtotal,
                GST = gst,
                DiscountAmount = discount,
                GrandTotal = subtotal + gst - discount,
                IsFirstOrder = isFirstOrder
            };

            return View(viewModel);
        }

        /// <summary>
        /// Process the order.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var userId = GetUserId();

            if (!ModelState.IsValid)
            {
                model.CartItems = await _cartService.GetCartItemsAsync(userId);
                var subtotal = await _cartService.GetCartTotalAsync(userId);
                var pastOrders = await _orderService.GetUserOrdersAsync(userId);
                model.IsFirstOrder = !pastOrders.Any();
                model.Subtotal = subtotal;
                model.GST = subtotal * 0.05m;
                model.DiscountAmount = model.IsFirstOrder ? subtotal * 0.20m : 0;
                model.GrandTotal = model.Subtotal + model.GST - model.DiscountAmount;
                return View(model);
            }

            var order = await _orderService.PlaceOrderAsync(
                userId, model.CustomerName, model.Phone, model.Address, model.City);

            if (order == null)
                return RedirectToAction("Index", "Cart");

            return RedirectToAction("Confirmation", new { id = order.Id });
        }

        /// <summary>
        /// Show order confirmation.
        /// </summary>
        public async Task<IActionResult> Confirmation(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return NotFound();

            return View(order);
        }

        /// <summary>
        /// Show user's order history.
        /// </summary>
        public async Task<IActionResult> History()
        {
            var userId = GetUserId();
            var orders = await _orderService.GetUserOrdersAsync(userId);

            var viewModel = new OrderHistoryViewModel
            {
                Orders = orders
            };

            return View(viewModel);
        }
    }
}
