using VANI.Dto;

namespace VANI.Services.Interfaces
{
    public interface IProductoService
    {
        IEnumerable<ProductoDto> GetAll();
        ProductoDto GetById(int id);
        void Save(ProductoDto dto);
    }
}