using Microsoft.AspNetCore.Mvc;

namespace Lab07.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
