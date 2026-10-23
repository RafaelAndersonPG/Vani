using VANI.Dto;

namespace VANI.Repositories.Interfaces
{
    public interface IInventarioRepository
    {
        IEnumerable<StockControlDto> GetControlStock();
        void AumentarStock(int idProducto, int cantidad, decimal costoCompra);
    }
}
