using VANI.Models;

namespace VANI.Repositories
{
    public interface IOrdenCompraRepository
    {
        IEnumerable<OrdenCompra> GetAll();
        OrdenCompra GetById(int id);
        void Add(OrdenCompra orden);
        void Update(OrdenCompra orden);
    }
}