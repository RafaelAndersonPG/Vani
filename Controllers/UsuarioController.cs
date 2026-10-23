using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VANI.Dto;
using VANI.Enums;
using VANI.Services.Interfaces;

namespace VANI.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly IUsuarioService _service;

        public UsuarioController(IUsuarioService service)
        {
            _service = service;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Rol") == RolEnum.ADMIN.ToString();
        }

        public IActionResult Index()
        {
            if (!IsAdmin())
            {
                return Unauthorized();
            }

            return View(_service.GetAll());
        }

        public IActionResult Create()
        {
            if (!IsAdmin())
            {
                return Unauthorized();
            }

            LoadRoles();
            return View("Save", new UsuarioDto());
        }

        public IActionResult Edit(int id)
        {
            if (!IsAdmin())
            {
                return Unauthorized();
            }

            LoadRoles();
            var usuario = _service.GetById(id);

            return View("Save", usuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(UsuarioDto dto)
        {
            if (!IsAdmin())
            {
                return Unauthorized();
            }

            if (dto.IdUsuario != 0 && string.IsNullOrWhiteSpace(dto.Password))
            {
                ModelState.Remove(nameof(dto.Password));
            }

            if (!ModelState.IsValid)
            {
                LoadRoles();
                return View("Save", dto);
            }

            try
            {
                _service.Save(dto);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                LoadRoles();
                return View("Save", dto);
            }
        }

        public IActionResult Disable(int id)
        {
            if (!IsAdmin())
            {
                return Unauthorized();
            }

            _service.Disable(id);
            return RedirectToAction(nameof(Index));
        }

        private void LoadRoles()
        {
            ViewBag.Roles = new List<SelectListItem>
            {
                new SelectListItem("ADMIN", "1"),
                new SelectListItem("USER", "2")
            };
        }
    }
}