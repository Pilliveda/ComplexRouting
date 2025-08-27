using Assignment2.ECommerceAdvancedRouting.Constraints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

builder.Services.Configure<RouteOptions>(options =>
{
    options.ConstraintMap.Add("validcategory", typeof(CategoryConstraint));
});

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

// Remove authentication middlewares if not configured.
// app.UseAuthentication();
// app.UseAuthorization();

app.MapControllerRoute(
    name: "productDetails",
    pattern: "Products/{category}/{id:int}",
    defaults: new { controller = "Products", action = "Details" }
);

app.MapControllerRoute(
    name: "filterProducts",
    pattern: "Products/Filter/{category:validcategory}/{priceRange}",
    defaults: new { controller = "Products", action = "Filter" }
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
public partial class Program { }