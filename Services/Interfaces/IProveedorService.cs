using VANI.Dto;

namespace VANI.Services.Interfaces
{
    public interface IProveedorService
    {
        IEnumerable<ProveedorDto> GetAll();
        void Save(ProveedorDto dto);
        void Delete(int id);
    }
}
