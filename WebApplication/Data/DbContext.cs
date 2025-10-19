using Microsoft.AspNetCore.Mvc;

namespace cimrim.Data
{
    public class DbContext : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
