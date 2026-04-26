using Microsoft.AspNetCore.Mvc;

namespace My_TutorApp_Project.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Changelog()
        {
            return View();
        }
    }
}
