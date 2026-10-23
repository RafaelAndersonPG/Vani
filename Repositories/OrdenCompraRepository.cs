using Microsoft.EntityFrameworkCore;
using VANI.Data;
using VANI.Models;

namespace VANI.Repositories
{
    public class OrdenCompraRepository : IOrdenCompraRepository
    {
        private readonly AppDbContext _context;

        public OrdenCompraRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<OrdenCompra> GetAll()
        {
            return _context.OrdenCompras
                .Include(x => x.IdProveedorNavigation)
                .Include(x => x.IdEstadoNavigation)
                .Include(x => x.IdUsuarioNavigation)
                .ToList();
        }

        public OrdenCompra GetById(int id)
        {
            return _context.OrdenCompras
                .Include(x => x.IdProveedorNavigation)
                .Include(x => x.OrdenCompraDetalles)
                    .ThenInclude(d => d.IdProductoNavigation)
                .Include(x => x.OrdenEstadoHistorials)
                    .ThenInclude(h => h.IdEstadoNavigation)
                .FirstOrDefault(x => x.IdOrden == id);
        }

        public void Add(OrdenCompra orden)
        {
            _context.OrdenCompras.Add(orden);

            _context.SaveChanges();
        }

        public void Update(OrdenCompra orden)
        {
            _context.OrdenCompras.Update(orden);

            _context.SaveChanges();
        }
    }
}