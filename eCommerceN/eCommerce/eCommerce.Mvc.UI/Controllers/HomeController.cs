
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using eCommerce.Mvc.UI.Models;
using eCommerce.Mvc.UI.Filters;

namespace eCommerce.Mvc.UI.Controllers;

[BajajController]
public class HomeController : Controller
{
    [BajajActionMethod]
    public IActionResult Index()
    {
        HttpContext.Session.SetString("Initialized", "true");
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }

    // Temporary action for testing exception middleware
    public IActionResult TestException()
    {
        throw new Exception("This is a test exception.");
    }
}
