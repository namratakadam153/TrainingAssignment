
using eCommerce.Application.Services;
using Microsoft.AspNetCore.Mvc;
using eCommerce.Domain.ViewModels;

namespace eCommerce.Mvc.UI.Areas.Products.Controllers;

[Area("Products")]
public class HomeController : Controller
{
    private readonly ProductService _productService;

    public HomeController(ProductService productService)
    {
        _productService = productService;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _productService.GetAllProductsAsync();

        return View(products);
    }

    public async Task<IActionResult> Details(int id) 
    {
        var product = await _productService.GetProductDetailsAsync(id);
        return View(product);

    }

    public async Task<IActionResult> CatWiseProducts(int id)
    {
        var allProducts = await _productService.GetAllProductsAsync();

        var products = allProducts
            .Where(p => p.CategoryId == id)
            .ToList();

        return View("Index", products);
    }
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] ProductSearchVm searchVm)
    {
        var result = await _productService.GetProductsAsync(searchVm);

        return Json(new
        {
            products = result.Products.Select(p => new
            {
                productId = p.ProductId,
                productName = p.ProductName,
                description = p.Description,
                unitPrice = p.UnitPrice,
                discount = p.Discount,
                shoeType = p.ShoeType,
                gender = p.Gender,
                picture = p.Picture
            }),
            totalRecords = result.TotalRecords,
            totalPages = result.TotalPages,
            pageNumber = result.PageNumber,
            pageSize = result.PageSize
        });
    }
}
