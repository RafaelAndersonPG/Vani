using Microsoft.EntityFrameworkCore;
using VANI.Data;
using VANI.Models;
using VANI.Repositories.Interfaces;

namespace VANI.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Usuario> GetAll() 
        {
            return _context.Usuarios.Include(u => u.IdRols).ToList(); 
        }

        public Usuario GetById(int id) 
        { 
            return _context.Usuarios.Include(u => u.IdRols).FirstOrDefault(u => u.IdUsuario == id); 
        }

        public void Add(Usuario usuario) 
        { 
            _context.Usuarios.Add(usuario); _context.SaveChanges(); 
        }
        public void Update(Usuario usuario) 
        {
            _context.Usuarios.Update(usuario); 
            _context.SaveChanges(); 
        }

        public Usuario GetByEmail(string email)
        {
            return _context.Usuarios
                .Include(u => u.IdRols)
                .FirstOrDefault(u => u.Email == email);
        }
    }
}
