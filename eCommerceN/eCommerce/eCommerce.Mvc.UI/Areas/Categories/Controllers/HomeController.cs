using eCommerce.Application.Services;
using eCommerce.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace eCommerce.Mvc.UI.Areas.Categories.Controllers;

[Area("Categories")]
public class HomeController : Controller
{
    private readonly CategoryService _categoryService;
    private readonly IMemoryCache _memoryCache;
    public HomeController(CategoryService categoryService, IMemoryCache memoryCache)
    {
        _categoryService = categoryService;
        _memoryCache = memoryCache;
    }
    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Bajaj Categories List!";
        IEnumerable<Category> categories = _memoryCache.Get("CategoriesCache") as IEnumerable<Category>;
        if (categories == null)
        {
            var cats = await _categoryService.GetAllCategoriesAsync();
            MemoryCacheEntryOptions options = new MemoryCacheEntryOptions()
            {
                AbsoluteExpiration = DateTime.Now.AddMinutes(45),
                SlidingExpiration = new TimeSpan(0, 5, 45)
            };

            _memoryCache.Set("CategoriesCache", cats, options);
            categories = cats;
        }
        return View(categories);
    }
    [Authorize(Roles ="Admin")]
    public IActionResult Create()
    {
        return View();
    }
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(Category category)
    {
        if (ModelState.IsValid)
        {
            int result = await _categoryService.RegisterNewCategory(category);
            if (result > 0)
            {
                _memoryCache.Remove("CategoriesCache");
                return RedirectToAction("Index");
            }
        }
        return View();
    }
}