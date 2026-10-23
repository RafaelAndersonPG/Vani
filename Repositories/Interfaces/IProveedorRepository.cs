using VANI.Models;

namespace VANI.Repositories.Interfaces
{
    public interface IProveedorRepository
    {
        IEnumerable<Proveedor> GetAll();
        Proveedor GetById(int id);
        void Add(Proveedor p);
        void Update(Proveedor p);
        bool ExisteRuc(string ruc);
        bool ExisteEnOrdenCompra(int idProveedor);
        void Delete(int idProveedor);
    }
}
