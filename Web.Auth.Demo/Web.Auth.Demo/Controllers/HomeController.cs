using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Web.Auth.Demo.Middelware;
using Web.Auth.Demo.Models;

namespace Web.Auth.Demo.Controllers
{
    public class HomeController : Controller
    {
        [Authorize]
        public IActionResult Index()
        {
            return View();
        }

        [AuthorizeRole("Admin")]
        public IActionResult AdminOnly()
        {
            return Content("Chào Admin!");
        }

        [AuthorizeRole("User")]
        public IActionResult UserOnly()
        {
            return Content("Chào User!");
        }
    }
}
