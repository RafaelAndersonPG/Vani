using VANI.Models;

namespace VANI.Repositories.Interfaces
{
    public interface IOrdenRepository
    {
        void CrearOrden(OrdenCompra orden, List<OrdenCompraDetalle> detalles);
    }
}
