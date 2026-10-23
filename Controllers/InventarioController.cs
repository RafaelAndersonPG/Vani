using Microsoft.AspNetCore.Mvc;
using VANI.Services.Interfaces;

namespace VANI.Controllers
{
    public class InventarioController : Controller
    {
        private readonly IInventarioService _service;

        public InventarioController(IInventarioService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var stock = _service.GetControlStock();

            return View(stock);
        }
    }
}