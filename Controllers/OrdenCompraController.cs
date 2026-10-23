using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VANI.Dto;
using VANI.Services.Interfaces;

namespace VANI.Controllers
{
    public class OrdenCompraController : Controller
    {
        private readonly IOrdenCompraService _service;

        private readonly IProveedorService _proveedorService;

        private readonly IProductoService _productoService;

        public OrdenCompraController(IOrdenCompraService service, IProveedorService proveedorService, IProductoService productoService)
        {
            _service = service;
            _proveedorService = proveedorService;
            _productoService = productoService;
        }

        public IActionResult Index()
        {
            return View(_service.GetAll());
        }

        public IActionResult Create()
        {
            LoadCombos();

            return View(new OrdenCompraCreateDto());
        }

        [HttpPost]
        public IActionResult Create(OrdenCompraCreateDto dto)
        {
            if (!dto.Detalles.Any())
            {
                ModelState.AddModelError("", "Debe agregar productos");
                LoadCombos();

                return View(dto);
            }

            int userId = HttpContext.Session.GetInt32("UserId").Value;
            _service.GenerarOrden(dto, userId);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Aprobar(int id)
        {
            _service.AprobarOrden(id);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Recibir(int id)
        {
            _service.RecibirOrden(id);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Rechazar(int id)
        {
            _service.RechazarOrden(id);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Detail(int id)
        {
            return View(_service.GetById(id));
        }

        private void LoadCombos()
        {
            ViewBag.Proveedores =_proveedorService.GetAll()
                .Select(x => new SelectListItem
                {
                    Text = x.Nombre,
                    Value = x.IdProveedor.ToString()
                }).ToList();

            ViewBag.Productos = _productoService.GetAll()
                .Select(x => new SelectListItem
                {
                    Text = $"{x.Nombre} - {x.Talla} - {x.Color}",
                    Value = x.IdProducto.ToString()
                }).ToList();
        }
    }
}