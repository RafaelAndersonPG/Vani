using VANI.Data;
using VANI.Models;
using VANI.Repositories.Interfaces;

namespace VANI.Repositories
{
    public class ProveedorRepository : IProveedorRepository
    {
        private readonly AppDbContext _context;

        public ProveedorRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Proveedor> GetAll()
        {
            return _context.Proveedors.ToList();
        }

        public Proveedor GetById(int id) 
        {
            return _context.Proveedors.Find(id);
        }

        public void Add(Proveedor p)
        {
            _context.Proveedors.Add(p);
            _context.SaveChanges();
        }

        public void Update(Proveedor p)
        {
            _context.Proveedors.Update(p);
            _context.SaveChanges();
        }

        public bool ExisteRuc(string ruc)
        {
            return _context.Proveedors.Any(x => x.Ruc == ruc);
        }

        public bool ExisteEnOrdenCompra(int idProveedor)
        {
            return _context.OrdenCompras
                .Any(o => o.IdProveedor == idProveedor);
        }

        public void Delete(int idProveedor)
        {
            var proveedor = _context.Proveedors
                .FirstOrDefault(p => p.IdProveedor == idProveedor);

            if (proveedor == null)
            {
                throw new Exception("Proveedor no encontrado.");
            }

            _context.Proveedors.Remove(proveedor);
            _context.SaveChanges();
        }
    }
}
