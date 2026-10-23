using Microsoft.AspNetCore.Mvc;
using VANI.Services.Interfaces;

namespace VANI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHomeService _homeService;
        public HomeController(IHomeService homeService)
        {
            _homeService = homeService;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var dashboard =
                _homeService.GetDashboardData();

            return View(dashboard);
        }
    }
}
