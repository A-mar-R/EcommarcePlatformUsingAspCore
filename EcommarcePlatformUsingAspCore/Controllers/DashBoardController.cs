using Microsoft.AspNetCore.Mvc;

namespace EcommarcePlatformUsingAspCore.Controllers
{
    public class DashBoardController : Controller
    {
        public IActionResult SellerDashboard()
        {
            string? seller = HttpContext.Session.GetString("key1");

            if (string.IsNullOrEmpty(seller))
            {
                return RedirectToAction("SellerLogin", "Home");
            }

            ViewBag.MySession = seller;
            return View();
        }
        public IActionResult UserDashboard()
        {
            string? user = HttpContext.Session.GetString("key");

            if (string.IsNullOrEmpty(user))
            {
                return RedirectToAction("UserLogin", "Home");
            }

            ViewBag.MySession = user;
            return View();
        }
    }
}
