using Microsoft.AspNetCore.Mvc;

namespace cimrim.Controllers
{
    public class HomeController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
