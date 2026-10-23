using VANI.Dto;
using VANI.Models;

namespace VANI.Utils
{
    public class ProveedorMapper
    {
        public static Proveedor ToEntity(ProveedorDto dto)
        {
            return new Proveedor
            {
                IdProveedor = dto.IdProveedor,
                Ruc = dto.RUC,
                Nombre = dto.Nombre,
                Contacto = dto.Contacto,
                Telefono = dto.Telefono,
                Email = dto.Email,
                Direccion = dto.Direccion,
                Activo = dto.Activo
            };
        }

        public static ProveedorDto ToDto(Proveedor p)
        {
            return new ProveedorDto
            {
                IdProveedor = p.IdProveedor,
                RUC = p.Ruc,
                Nombre = p.Nombre,
                Contacto = p.Contacto,
                Telefono = p.Telefono,
                Email = p.Email,
                Direccion = p.Direccion,
                Activo = p.Activo ?? true
            };
        }
    }
}