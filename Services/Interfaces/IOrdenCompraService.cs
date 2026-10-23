using VANI.Dto;

namespace VANI.Services.Interfaces
{
    public interface IOrdenCompraService
    {
        IEnumerable<OrdenCompraListDto> GetAll();
        OrdenCompraViewDto GetById(int id);
        void GenerarOrden(OrdenCompraCreateDto dto, int userId);
        void AprobarOrden(int idOrden);
        void RecibirOrden(int idOrden);
        void RechazarOrden(int idOrden);
    }
}