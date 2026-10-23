using VANI.Dto;

namespace VANI.Services.Interfaces
{
    public interface IInventarioService
    {
        IEnumerable<StockControlDto> GetControlStock();
    }
}
