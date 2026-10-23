using VANI.Dto;
using VANI.Models;

namespace VANI.Utils
{
    public class UsuarioMapper
    {
        public static UsuarioDto ToDto(Usuario u)
        {
            return new UsuarioDto
            {
                IdUsuario = u.IdUsuario,
                Nombre = u.Nombre,
                Email = u.Email,
                Activo = u.Activo ?? true,
                IdRol = u.IdRols.FirstOrDefault()?.IdRol ?? 0
            };
        }

        public static Usuario ToEntity(UsuarioDto dto)
        {
            return new Usuario
            {
                IdUsuario = dto.IdUsuario,
                Nombre = dto.Nombre,
                Email = dto.Email,
                PasswordHash = dto.Password,
                Activo = dto.Activo
            };
        }
    }
}
