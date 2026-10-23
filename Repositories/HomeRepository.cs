using VANI.Data;
using VANI.Dto;
using VANI.Enums;
using VANI.Repositories.Interfaces;

namespace VANI.Repositories
{
    public class HomeRepository : IHomeRepository
    {
        private readonly AppDbContext _context;
        
        public HomeRepository(AppDbContext context)
        {
            _context = context;
        }

        public DashboardDto GetDashboardData()
        {
            return new DashboardDto
            {
                ProductosStockBajo = _context.Inventarios.Count(i => i.Stock <= i.StockMinimo),
                OrdenesPendientes = _context.OrdenCompras.Count(o => o.IdEstado != (int) EstadoOrdenCompraEnum.Recibida),
                ProductosRegistrados =_context.Productos.Count(),
                ProveedoresActivos = _context.Proveedors.Count(p => p.Activo == true)
            };
        }
    }
}
