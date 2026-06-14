using EcommarcePlatformUsingAspCore.Models;
using Microsoft.AspNetCore.Mvc;

namespace EcommarcePlatformUsingAspCore.Controllers
{
    public class HomeController : Controller
    {
        private readonly EcommarceDbContext context;

        public HomeController(EcommarceDbContext context)
        {
            this.context = context;
        }
        public IActionResult Login()
        {
            return View();
        }
        public IActionResult UserLogin()
        {
            return View();
        }
        [HttpPost]
        public IActionResult UserLogin(UserInfo user)
        {
            var myuser = context.UserInfos.Where(x => x.Email == user.Email && x.Password == user.Password).FirstOrDefault();
            if (myuser != null)
            {
                HttpContext.Session.SetString("key", myuser.FirstName);
                TempData["Message2"] = "Login Successfull....!";
                return RedirectToAction("UserDashboard","DashBoard");
            }
            else
            {
                TempData["Message1"] = "Invalid Password And User Name";
            }
            return View();
        }
        public IActionResult UserLogout()
        {
            var username = HttpContext.Session.GetString("key");

            if (string.IsNullOrEmpty(username))
            {
                // session already empty → user is not logged in
              
                return RedirectToAction("UserLogin", "Home");
            }

            // session exists → clear it
            HttpContext.Session.Clear();

            TempData["Message19"] = "User Logout successfully....!";
            return RedirectToAction("UserLogin", "Home");
        }
        public IActionResult SellerLogin()
        {
            return View();
        }
        [HttpPost]
        public IActionResult SellerLogin(SellerInfo seller)
        {
            var myseller = context.SellerInfos.Where(x => x.SellerEmail == seller.SellerEmail && x.SellerPassword == seller.SellerPassword).FirstOrDefault();
            if (myseller != null)
            {
                HttpContext.Session.SetString("key1", myseller.SellerFirstName);
                TempData["Message4"] = "Login Successfull....!";
                return RedirectToAction("SellerDashboard", "DashBoard");
            }
            else
            {
                TempData["Message3"] = "Invalid Password And User Name";
            }
            return View();
        }
        
        public IActionResult RegisterUser()
        {
            return View();
        }
        [HttpPost]
        public IActionResult RegisterUser(UserInfo user)
        {
            if (!ModelState.IsValid)
                return View(user);

            bool emailExists =
                context.UserInfos.Any(x => x.Email == user.Email) ||
                context.SellerInfos.Any(x => x.SellerEmail == user.Email);

            bool phoneExists =
                context.UserInfos.Any(x => x.Phone == user.Phone) ||
                context.SellerInfos.Any(x => x.SellerPhone == user.Phone);

            if (emailExists && phoneExists)
            {
                TempData["Message9"] = "Email and Phone already exist!";
                return RedirectToAction("RegisterUser");
            }

            if (emailExists)
            {
                TempData["Message10"] = "Email already exists!";
                return RedirectToAction("RegisterUser");
            }

            if (phoneExists)
            {
                TempData["Message11"] = "Phone already exists!";
                return RedirectToAction("RegisterUser");
            }

            context.UserInfos.Add(user);
            context.SaveChanges();

            TempData["Message"] = "Registration successful! Please login.";
            return RedirectToAction("UserLogin");
        }
        public IActionResult RegisterSeller()
        {
            return View();
        }
        [HttpPost]
        public IActionResult RegisterSeller(SellerInfo seller)
        {
            if (!ModelState.IsValid)
                return View(seller);

            bool emailExists =
                context.SellerInfos.Any(x => x.SellerEmail == seller.SellerEmail) ||
                context.UserInfos.Any(x => x.Email == seller.SellerEmail);

            bool phoneExists =
               context.SellerInfos.Any(x => x.SellerPhone == seller.SellerPhone) ||
                context.UserInfos.Any(x => x.Phone == seller.SellerPhone);

            if (emailExists && phoneExists)
            {
                TempData["Message12"] = "Email and Phone already exist!";
                return RedirectToAction("RegisterSeller");
            }

            if (emailExists)
            {
                TempData["Message13"] = "Email already exists!";
                return RedirectToAction("RegisterSeller");
            }

            if (phoneExists)
            {
                TempData["Message14"] = "Phone already exists!";
                return RedirectToAction("RegisterSeller");
            }

            context.SellerInfos.Add(seller);
            context.SaveChanges();

            TempData["Message5"] = "Registration successful! Please login.";
            return RedirectToAction("SellerLogin");
        }
        public IActionResult ForgotUserPassword()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ForgotUserPassword(string email)
        {
            var user = context.UserInfos.FirstOrDefault(x => x.Email == email);
            if (user == null)
            {
                TempData["Message6"] = "User Email or User not found";
                return View();
            }
            HttpContext.Session.SetString("ResetEmail", email);
            TempData["Message7"] = "User  found Successfully ...";
            return RedirectToAction("ChangeUserPassword");
        }
        public IActionResult ForgotSellerPassword()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ForgotSellerPassword(string email)
        {
            var seller = context.SellerInfos.FirstOrDefault(x => x.SellerEmail == email);
            if (seller == null)
            {
                TempData["Message15"] = "Seller Email or Seller not found";
                return View();
            }
            HttpContext.Session.SetString("ResetEmail1", email);
            TempData["Message16"] = "Seller  found Successfully ...";
            return RedirectToAction("ChangeSellerPassword");
        }
        public IActionResult ChangeUserPassword()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ChangeUserPassword(UserInfo model)
        {
            string? email = HttpContext.Session.GetString("ResetEmail");

            if (string.IsNullOrEmpty(email))
                return RedirectToAction("ForgotUserPassword");

            var user = context.UserInfos.FirstOrDefault(x => x.Email == email);

            if (user == null)
                return RedirectToAction("ForgotUserPassword");

            if (string.IsNullOrEmpty(model.Password) || model.Password != model.ConfirmPassword)
            {
                return View();
            }
            if (user.Password == model.Password)
            {
                TempData["Message8"] = "New password cannot be same as old password";
                return View();
            }

            user.Password = model.Password;   // update the TRACKED entity, not model
            context.SaveChanges();
            TempData["Message8"] = "Password Changed Successfully.....!";
            HttpContext.Session.Remove("ResetEmail");
            return RedirectToAction("UserLogin");
        }
        public IActionResult ChangeSellerPassword()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ChangeSellerPassword(SellerInfo model)
        {
            string? email = HttpContext.Session.GetString("ResetEmail1");

            if (string.IsNullOrEmpty(email))
                return RedirectToAction("ForgotSellerPassword");

            var seller = context.SellerInfos.FirstOrDefault(x => x.SellerEmail == email);

            if (seller == null)
                return RedirectToAction("ForgotSellerPassword");

            if (string.IsNullOrEmpty(model.SellerPassword) || model.SellerPassword != model.ConfirmPassword)
            {
                return View();
            }
            if (seller.SellerPassword == model.SellerPassword)
            {
                TempData["Message17"] = "New password cannot be same as old password";
                return View();
            }

            seller.SellerPassword = model.SellerPassword;   // update the TRACKED entity, not model
            context.SaveChanges();
            TempData["Message18"] = "Password Changed Successfully.....!";
            HttpContext.Session.Remove("ResetEmail1");
            return RedirectToAction("SellerLogin");
        }
    }
}
