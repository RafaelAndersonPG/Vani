using VANI.Dto;

namespace VANI.Services.Interfaces
{
    public interface IUsuarioService
    {
        IEnumerable<UsuarioDto> GetAll();

        UsuarioDto GetById(int id);

        void Save(UsuarioDto dto);

        void Disable(int id);
    }

}