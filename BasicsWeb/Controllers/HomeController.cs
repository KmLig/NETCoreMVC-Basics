using System.Diagnostics;
using BasicsWeb.Models;
using Microsoft.AspNetCore.Mvc;

namespace BasicsWeb.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View("Privacy");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
