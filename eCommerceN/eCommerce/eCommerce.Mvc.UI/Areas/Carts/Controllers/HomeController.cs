
using eCommerce.Application.Services;
using eCommerce.Domain;
using eCommerce.Dal;
using eCommerce.Mvc.UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Mvc.UI.Areas.Carts.Controllers
{
    [Area("Carts")]
    public class HomeController(
        CartsService _cartsService,
        CartItemsService _cartItemsService,
        CommonQueriesService _commonQueriesService,
        ECommerceDbContext _dbContext,
        ProductService _productService) : Controller
    {
        public async Task<IActionResult> YourCart()
        {
            int? cartId = HttpContext.Session.GetInt32("CartId");

            var model = new CartPageVm();

            if (cartId == null)
            {
                return View(model);
            }

            model.CartId = cartId.Value;

            // Same images used in Products/Index.cshtml
            string[] dummyImages =
            {
                "https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=800&q=80",
                "https://images.unsplash.com/photo-1608231387042-66d1773070a5?auto=format&fit=crop&w=800&q=80",
                "https://images.unsplash.com/photo-1600185365483-26d7a4cc7519?auto=format&fit=crop&w=800&q=80",
                "https://images.unsplash.com/photo-1460353581641-37baddab0fa2?auto=format&fit=crop&w=800&q=80",
                "https://images.unsplash.com/photo-1525966222134-fcfa99b8ae77?auto=format&fit=crop&w=800&q=80",
                "https://images.unsplash.com/photo-1495555961986-6d4c1ecb7be3?auto=format&fit=crop&w=800&q=80",
                "https://images.unsplash.com/photo-1543163521-1bf539c55dd2?auto=format&fit=crop&w=800&q=80",
                "https://images.unsplash.com/photo-1514989940723-e8e51635b782?auto=format&fit=crop&w=800&q=80"
            };

            // Get products in the same order as Products page
            var allProducts = await _productService.GetAllProductsAsync();

            var imageLookup = allProducts
                .Select((product, index) => new
                {
                    product.ProductId,
                    ImageUrl = dummyImages[index % dummyImages.Length]
                })
                .ToDictionary(x => x.ProductId, x => x.ImageUrl);

            // Get cart products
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

            // Assign the same image used on Products page
            foreach (var item in model.Items)
            {
                if (imageLookup.TryGetValue(item.ProductId, out var imageUrl))
                {
                    item.ImageUrl = imageUrl;
                }
            }

            return View(model);
        }

        public async Task<IActionResult> AddToCart(
            int productId, int quantity = 1, int size = 7)
        {
            if (HttpContext.Session.GetInt32("CartId") == null)
            {
                Cart cart = new Cart()
                {
                    CartDate = DateTime.Now,
                    CustomerId = 1
                };

                await _cartsService.CreateNewCart(cart);

                HttpContext.Session.SetInt32("CartId", cart.CartId);
            }

            CartItem cartItem = new CartItem()
            {
                CartId = Convert.ToInt32(
                    HttpContext.Session.GetInt32("CartId")),
                ProductId = productId,
                Quantity = quantity,
                Size = size
            };

            int result = await _cartItemsService.AddNewCartItem(cartItem);

            if (result > 0)
            {
                return RedirectToAction("YourCart");
            }

            return View();
        }
    }
}
