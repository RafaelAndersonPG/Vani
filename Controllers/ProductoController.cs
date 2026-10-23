using Microsoft.AspNetCore.Mvc;
using VANI.Dto;
using VANI.Services.Interfaces;

namespace VANI.Controllers
{
    public class ProductoController : Controller
    {
        private readonly IProductoService _service;

        public ProductoController(IProductoService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            return View(_service.GetAll());
        }

        public IActionResult Create()
        {
            return View("Save", new ProductoDto
            {
                StockActual = 0
            });
        }

        public IActionResult Edit(int id)
        {
            return View("Save", _service.GetById(id));
        }

        [HttpPost]
        public IActionResult Save(ProductoDto dto)
        {
            _service.Save(dto);

            return RedirectToAction(nameof(Index));
        }
    }
}