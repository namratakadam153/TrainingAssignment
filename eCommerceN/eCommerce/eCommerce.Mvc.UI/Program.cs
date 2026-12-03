
using eCommerce.Application;
using eCommerce.Dal;
using eCommerce.Infrastructure;
using Microsoft.EntityFrameworkCore;
using eCommerce.Application.Services;
using eCommerce.Mvc.UI.Data;
using Microsoft.AspNetCore.Identity;
using eCommerce.Mvc.UI.Filters;
using eCommerce.Mvc.UI.CustomMiddlewares;
using eCommerce.Mvc.UI.Services;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ECommerceDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("eCommConStr"));
});

// Register SecurityDbContext
builder.Services.AddDbContext<SecurityDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("eCommConStr"));
});

// Identity Configuration
builder.Services.AddDefaultIdentity<ApplicationUser>(
    options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<SecurityDbContext>();

// Register Infrastructure and Application Services
builder.Services.AddInfrastructureRegistrations();
builder.Services.AddServiceRegistrations();

builder.Services.AddHttpClient<RazorpayService>();

// Session Configuration
builder.Services.AddSession(sessionConfig =>
{
    sessionConfig.Cookie.HttpOnly = true;
    sessionConfig.Cookie.IsEssential = true;
});

// MVC Configuration
builder.Services.AddControllersWithViews(config =>
{
    config.Filters.Add(new BajajGlobleFilter());
});

builder.Services.AddScoped<CategoryService>();
builder.Services.AddMemoryCache();
builder.Services.AddRazorPages();

// QuestPDF License
QuestPDF.Settings.License =
    QuestPDF.Infrastructure.LicenseType.Community;

var app = builder.Build();

// Configure the HTTP request pipeline.

// 1. Custom Exception Handling Middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

// 2. HTTPS Redirection
app.UseHttpsRedirection();

// 3. Inline Logging Middleware
app.Use(async (context, next) =>
{
    Console.WriteLine(
        $"Before function middleware: {context.Request.Path}");

    await next();

    Console.WriteLine(
        $"After function middleware: {context.Request.Path}");
});

// 4. Custom Logging Middleware
app.UseMiddleware<LoggingMiddleware>();

// 5. Routing
app.UseRouting();

// 6. Session
app.UseSession();

// 7. Authentication
app.UseAuthentication();

// 8. Authorization
app.UseAuthorization();

// 9. Static Assets
app.MapStaticAssets();

// 10. Area Route
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// 11. Default Route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// 12. Razor Pages
app.MapRazorPages();

// Seed Security Data
#region Seed Security Data

using (var scope = app.Services.CreateScope())
{
    var roleManager =
        scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    var roles = new[] { "Admin", "Customer" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}

// Create Admin User
using (var scope = app.Services.CreateScope())
{
    var userManager =
        scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    string adminUser = "admin@ecommerce.com";
    string adminPassword = "Welcome@123";

    if (await userManager.FindByEmailAsync(adminUser) == null)
    {
        var user = new ApplicationUser()
        {
            UserName = adminUser,
            Email = adminUser
        };

        await userManager.CreateAsync(user, adminPassword);
        await userManager.AddToRoleAsync(user, "Admin");
    }
}

#endregion

app.Run();
