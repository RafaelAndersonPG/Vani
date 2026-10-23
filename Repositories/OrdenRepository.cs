using VANI.Data;
using VANI.Models;
using VANI.Repositories.Interfaces;

namespace VANI.Repositories
{
    public class OrdenRepository : IOrdenRepository
    {
        private readonly AppDbContext _context;

        public OrdenRepository(AppDbContext context)
        {
            _context = context;
        }

        public void CrearOrden(OrdenCompra orden, List<OrdenCompraDetalle> detalles)
        {
            _context.OrdenCompras.Add(orden);
            _context.SaveChanges();

            foreach (var d in detalles)
            {
                d.IdOrden = orden.IdOrden;
            }

            _context.OrdenCompraDetalles.AddRange(detalles);
            _context.SaveChanges();
        }
    }
}
