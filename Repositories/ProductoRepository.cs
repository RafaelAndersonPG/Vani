using Microsoft.EntityFrameworkCore;
using VANI.Data;
using VANI.Models;
using VANI.Repositories.Interfaces;

namespace VANI.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly AppDbContext _context;

        public ProductoRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Producto> GetAll()
        {
            return _context.Productos
                .Include(x => x.Inventarios)
                .ToList();
        }

        public Producto GetById(int id)
        {
            return _context.Productos
                .Include(x => x.Inventarios)
                .FirstOrDefault(x => x.IdProducto == id);
        }

        public void Add(Producto producto)
        {
            _context.Productos.Add(producto);

            _context.SaveChanges();
        }

        public void Update(Producto producto)
        {
            _context.Productos.Update(producto);

            _context.SaveChanges();
        }
    }
}