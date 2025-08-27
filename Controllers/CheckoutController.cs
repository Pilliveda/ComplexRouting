using Microsoft.AspNetCore.Mvc;

namespace Assignment2.ECommerceAdvancedRouting.Controllers
{
    public class CheckoutController : Controller
    {
        [Route("Checkout")]
        public IActionResult Index()
        {
            // For now, simulate user not logged in by always redirecting
            bool isLoggedIn = User.Identity.IsAuthenticated;

            if (!isLoggedIn)
            {
                // Redirect unauthenticated users to login page
                return RedirectToAction("Login", "Account");
            }

            // Show checkout page for logged in users
            return View();
        }
    }
}
