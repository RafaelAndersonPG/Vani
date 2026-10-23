using Microsoft.AspNetCore.Mvc;
using VANI.Dto;
using VANI.Enums;
using VANI.Services.Interfaces;

namespace VANI.Controllers
{
    public class ProveedorController : Controller
    {
        private readonly IProveedorService _service;

        public ProveedorController(IProveedorService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var proveedores = _service.GetAll();
            return View(proveedores);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("Rol") != RolEnum.ADMIN.ToString())
            {
                return Unauthorized();
            }

            return View(new ProveedorDto());
        }

        [HttpPost]
        public IActionResult Save(ProveedorDto dto)
        {
            if (!ModelState.IsValid)
                return View("Create", dto);

            try
            {
                _service.Save(dto);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(nameof(dto.RUC), ex.Message);
                return View("Create", dto);
            }
        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
            var proveedor = _service.GetAll().FirstOrDefault(x => x.IdProveedor == id);

            if (proveedor == null)
                return NotFound();

            return View("Create", proveedor);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("Rol") != RolEnum.ADMIN.ToString())
            {
                return Unauthorized();
            }

            try
            {
                _service.Delete(id);
                TempData["Success"] = "Proveedor eliminado correctamente.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Warning"] = ex.Message;
            }
            catch (Exception ex)
            {
                TempData["Warning"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}