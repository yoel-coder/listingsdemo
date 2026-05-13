using Listingdemo;
using ListingsDemo.web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace listingsDemo.web.Controllers
{
    public class HomeController : Controller
    {
        private string _connectionString = @"Data Source =.\sqlexpress;Initial Catalog=Ads;Integrated Security=True;TrustServerCertificate=true;";
        public IActionResult Index()
        {
            var repo = new UserRepository(_connectionString);
           
            var pvm = new HomeviewModel();
            var email =(User.Identity.Name);
            if (!string.IsNullOrEmpty(email) )
            {
                pvm.user=repo.returnuserByEmail(email);
            }
            else
            {
                pvm.user=new User();
            }


                pvm.listings = repo.GetListings();
            if (TempData["message"] != null)
            {
                pvm.message = (string)TempData["message"];
            }
            return View(pvm);
           
        }
        [Authorize]
        public IActionResult MyAccount()
        {
            var repo = new UserRepository(_connectionString);
            var user = repo.returnuserByEmail(User.Identity.Name);
            var pvm = new HomeviewModel();
          pvm.listings = repo.GetListings(user.Id);
            return View(pvm);
            

        }
        [HttpPost]
        public IActionResult delete(int id)
        {
            var repo = new UserRepository(_connectionString);
            var user = repo.returnuserByEmail(User.Identity.Name);
            repo.Delete(id,user);
            return Redirect("/home/index");

        }
        public IActionResult Login()
        {
            var pvm = new HomeviewModel();
            if (TempData["message"] != null)
            {
                pvm.message = (string)TempData["message"];
            }
            return View(pvm);
        }
        [HttpPost]
        public IActionResult Login(string email,string password)
        {
            var repo = new UserRepository(_connectionString);
           var user = repo.Login(email, password);
            if (user==null)
            {
                TempData["message"] = "invalid input!!";
                return Redirect("/home/login");
            }
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Email, email)
            };
            HttpContext.SignInAsync(new ClaimsPrincipal(
                   new ClaimsIdentity(claims, "Cookies", ClaimTypes.Email, "roles"))
               ).Wait();

            return Redirect("/home/index");
        }
        [Authorize]
        public IActionResult NewAd()
        {
            return View();
        }
       
        [HttpPost]
        public IActionResult NewAd(string phonenumber,string text)
        {
            var repo = new UserRepository(_connectionString);
            var user = repo.returnuserByEmail(User.Identity.Name);
           var listing = new Listing{ Text=text,PhoneNumber=phonenumber};
            repo.PostListing(listing,user);
            TempData["message"] = "Ad was sucsessfuly created!!!!!";
            return Redirect("/home/index");
        }
        public IActionResult SignUp()
        {
            var pvm = new HomeviewModel();
            if (TempData["message"] != null)
            {
                pvm.message = (string)TempData["message"];
            }
            return View(pvm);
        }
        [HttpPost]
        public IActionResult SignUp(User user,string password)
        {
            
            var repo = new UserRepository(_connectionString);
            var emailavail = repo.emailAvail(user.Email);
            if (!emailavail)
            {
                TempData["message"] = "Email in use already!!";
                return Redirect("/home/SignUp");
            }
            repo.AddUser(user, password);
            return Redirect("/home/login");
        }

        public IActionResult Logout()
        {
            HttpContext.SignOutAsync().Wait();
            return Redirect("/");
        }
    }
}
