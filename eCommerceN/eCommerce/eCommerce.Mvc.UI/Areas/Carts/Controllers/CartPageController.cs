
using eCommerce.Dal;
using eCommerce.Domain;
using eCommerce.Mvc.UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Mvc.UI.Areas.Carts.Controllers
{
    [Area("Carts")]
    public class CartPageController : Controller
    {
        private readonly ECommerceDbContext _dbContext;

        public CartPageController(ECommerceDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Display Cart
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int? cartId = HttpContext.Session.GetInt32("CartId");

            var model = new CartPageVm();

            if (cartId == null)
            {
                return View(model);
            }

            model.CartId = cartId.Value;

            model.Items = await (
                from cartItem in _dbContext.CartItems
                join product in _dbContext.Products
                    on cartItem.ProductId equals product.ProductId
                join category in _dbContext.Categories
                    on product.CategoryId equals category.CategoryId
                where cartItem.CartId == cartId.Value
                select new CartLineVm
                {
                    CartItemId = cartItem.CartItemId,
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    CategoryName = category.CategoryName,
                    Picture = product.Picture,
                    UnitPrice = product.UnitPrice,
                    Discount = product.Discount,
                    Quantity = cartItem.Quantity,
                    Size = cartItem.Size
                }
            ).ToListAsync();

            return View(model);
        }

        // Update Quantity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(
            int cartItemId, int quantity)
        {
            int? cartId = HttpContext.Session.GetInt32("CartId");

            if (cartId == null || quantity < 1 || quantity > 2)
            {
                return RedirectToAction(
                    "YourCart", "Home", new { area = "Carts" });
            }

            var item = await _dbContext.CartItems.FirstOrDefaultAsync(
                x => x.CartItemId == cartItemId &&
                     x.CartId == cartId.Value);

            if (item != null)
            {
                item.Quantity = quantity;
                await _dbContext.SaveChangesAsync();
            }

            return RedirectToAction(
                "YourCart", "Home", new { area = "Carts" });
        }

        // Delete Particular Product
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveItem(int cartItemId)
        {
            int? cartId = HttpContext.Session.GetInt32("CartId");

            if (cartId == null)
            {
                return RedirectToAction(
                    "YourCart", "Home", new { area = "Carts" });
            }

            var item = await _dbContext.CartItems.FirstOrDefaultAsync(
                x => x.CartItemId == cartItemId &&
                     x.CartId == cartId.Value);

            if (item != null)
            {
                _dbContext.CartItems.Remove(item);
                await _dbContext.SaveChangesAsync();
            }

            return RedirectToAction(
                "YourCart", "Home", new { area = "Carts" });
        }

        // Empty Entire Cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EmptyCart()
        {
            int? cartId = HttpContext.Session.GetInt32("CartId");

            if (cartId != null)
            {
                var items = await _dbContext.CartItems
                    .Where(x => x.CartId == cartId.Value)
                    .ToListAsync();

                _dbContext.CartItems.RemoveRange(items);

                await _dbContext.SaveChangesAsync();
            }

            return RedirectToAction(
                "YourCart", "Home", new { area = "Carts" });
        }

        // Checkout Summary
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var model = await GetCartModel();

            if (model.Items.Count == 0)
            {
                return RedirectToAction(
                    "YourCart", "Home", new { area = "Carts" });
            }

            return View(model);
        }

        private async Task<CartPageVm> GetCartModel()
        {
            int? cartId = HttpContext.Session.GetInt32("CartId");

            var model = new CartPageVm();

            if (cartId == null)
            {
                return model;
            }

            model.CartId = cartId.Value;

            model.Items = await (
                from cartItem in _dbContext.CartItems
                join product in _dbContext.Products
                    on cartItem.ProductId equals product.ProductId
                join category in _dbContext.Categories
                    on product.CategoryId equals category.CategoryId
                where cartItem.CartId == cartId.Value
                select new CartLineVm
                {
                    CartItemId = cartItem.CartItemId,
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    CategoryName = category.CategoryName,
                    Picture = product.Picture,
                    UnitPrice = product.UnitPrice,
                    Discount = product.Discount,
                    Quantity = cartItem.Quantity,
                    Size = cartItem.Size
                }
            ).ToListAsync();

            return model;
        }
    }
}
