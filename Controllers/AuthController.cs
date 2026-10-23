using Microsoft.AspNetCore.Mvc;
using VANI.Dto;
using VANI.Services.Interfaces;

namespace VANI.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var user = _authService.ValidateUser(dto);

            if (user == null)
            {
                ViewBag.Error = "Credenciales inválidas.";
                return View(dto);
            }

            if (user.Activo != true)
            {
                ViewBag.Error = "Tu usuario está desactivado. Contacta al administrador.";
                return View(dto);
            }

            var rol = user.IdRols.FirstOrDefault();

            if (rol == null || string.IsNullOrWhiteSpace(rol.Nombre))
            {
                ViewBag.Error = "Tu usuario no tiene un rol asignado. Contacta al administrador.";
                return View(dto);
            }

            HttpContext.Session.SetInt32("UserId", user.IdUsuario);
            HttpContext.Session.SetString("UserName", user.Nombre);
            HttpContext.Session.SetString("Rol", rol.Nombre);

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }
}