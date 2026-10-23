using VANI.Models;

namespace VANI.Repositories.Interfaces
{
    public interface IUsuarioRepository
    {
        Usuario GetByEmail(string email);
        IEnumerable<Usuario> GetAll();
        Usuario GetById(int id);
        void Add(Usuario usuario);
        void Update(Usuario usuario);
    }
}
