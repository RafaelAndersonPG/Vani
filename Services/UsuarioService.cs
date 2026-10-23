using VANI.Data;
using VANI.Dto;
using VANI.Models;
using VANI.Repositories;
using VANI.Repositories.Interfaces;
using VANI.Services.Interfaces;
using VANI.Utils;

namespace VANI.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repository;
        
        private readonly AppDbContext _context;

        public UsuarioService(
            IUsuarioRepository repository,
            AppDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        public IEnumerable<UsuarioDto> GetAll()
        {
            return _repository
                .GetAll()
                .Select(UsuarioMapper.ToDto);
        }

        public UsuarioDto GetById(int id)
        {
            var user = _repository.GetById(id);

            return UsuarioMapper.ToDto(user);
        }


        public void Save(UsuarioDto dto)
        {
            var rol = _context.Rols.FirstOrDefault(r => r.IdRol == dto.IdRol);

            if (rol == null)
            {
                throw new Exception("El rol seleccionado no existe.");
            }

            if (dto.IdUsuario == 0)
            {
                if (string.IsNullOrWhiteSpace(dto.Password))
                {
                    throw new Exception("La contraseña es obligatoria.");
                }

                var nuevoUsuario = new Usuario
                {
                    Nombre = dto.Nombre,
                    Email = dto.Email,
                    Activo = dto.Activo,
                    FechaCreacion = DateTime.Now,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
                };

                nuevoUsuario.IdRols.Add(rol);

                _repository.Add(nuevoUsuario);
                return;
            }

            var usuario = _repository.GetById(dto.IdUsuario);

            if (usuario == null)
            {
                throw new Exception("Usuario no encontrado.");
            }

            usuario.Nombre = dto.Nombre;
            usuario.Email = dto.Email;
            usuario.Activo = dto.Activo;

            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            }

            usuario.IdRols.Clear();
            usuario.IdRols.Add(rol);

            _repository.Update(usuario);
        }


        public void Disable(int id)
        {
            var usuario = _repository.GetById(id);
            usuario.Activo = false;
            _repository.Update(usuario);
        }
    }
}
