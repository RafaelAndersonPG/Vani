using VANI.Data;
using VANI.Dto;
using VANI.Enums;
using VANI.Repositories.Interfaces;

namespace VANI.Repositories
{
    public class InventarioRepository : IInventarioRepository
    {
        private readonly AppDbContext _context;

        public InventarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<StockControlDto> GetControlStock()
        {
            var data =
                from inv in _context.Inventarios
                join prod in _context.Productos
                on inv.IdProducto equals prod.IdProducto

                select new StockControlDto
                {
                    IdProducto = prod.IdProducto,

                    NombreProducto = prod.Nombre,

                    Marca = prod.Marca,

                    Talla = prod.Talla,

                    Color = prod.Color,

                    StockActual = inv.Stock ?? 0,

                    StockMinimo = inv.StockMinimo ?? 0,

                    ParesSolicitados = _context.OrdenCompraDetalles
                    .Where(d => d.IdProducto == prod.IdProducto && 
                            d.IdOrdenNavigation.IdEstado != (int)EstadoOrdenCompraEnum.Rechazada &&
                            d.IdOrdenNavigation.IdEstado != (int)EstadoOrdenCompraEnum.Recibida)
                    .Sum(d => (int?)d.Cantidad) ?? 0
                };

            return data.ToList();
        }

        public void AumentarStock(int idProducto, int cantidad, decimal costoCompra)
        {
            var inventario = _context.Inventarios.FirstOrDefault(x => x.IdProducto == idProducto);

            if (inventario != null)
            {
                inventario.Stock += cantidad;
                inventario.CostoCompra = costoCompra;
                _context.SaveChanges();
            }
        }
    }
}
