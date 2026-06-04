using Microsoft.AspNetCore.Mvc;

namespace My_TutorApp_Project.Controllers
{
    /// <summary>
    /// Handles the public-facing pages of the EduConnect application.
    /// Provides access to the landing page and the project's changelog.
    /// </summary>
    public class HomeController : Controller
    {
        /// <summary>
        /// Renders the public landing page (homepage) for unauthenticated users.
        /// Serves as the entry point to the application.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> rendering the default Index view.</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Displays the application's version history and update notes.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> rendering the Changelog view.</returns>
        public IActionResult Changelog()
        {
            return View();
        }
    }
}
