using VANI.Dto;
using VANI.Repositories.Interfaces;
using VANI.Services.Interfaces;
using VANI.Utils;

namespace VANI.Services
{
    public class ProveedorService : IProveedorService
    {
        private readonly IProveedorRepository _proveedorRepository;
        
        public ProveedorService(IProveedorRepository proveedorRepository)
        {
            _proveedorRepository = proveedorRepository;
        }

        public IEnumerable<ProveedorDto> GetAll()
        {
            return _proveedorRepository
                .GetAll()
                .Select(ProveedorMapper.ToDto);
        }

        public void Save(ProveedorDto dto)
        {
            if (dto.IdProveedor == 0)
            {
                if (_proveedorRepository.ExisteRuc(dto.RUC))
                {
                    throw new Exception("El RUC ya se encuentra registrado.");
                }

                _proveedorRepository.Add(ProveedorMapper.ToEntity(dto));
                return;
            }

            var proveedor = _proveedorRepository.GetById(dto.IdProveedor);

            if (proveedor == null)
            {
                throw new Exception("Proveedor no encontrado");
            }

            proveedor.Contacto = dto.Contacto;
            proveedor.Telefono = dto.Telefono;
            proveedor.Email = dto.Email;
            proveedor.Direccion = dto.Direccion;
            proveedor.Activo = dto.Activo;

            _proveedorRepository.Update(proveedor);
        }

        public void Delete(int id)
        {
            var proveedor = _proveedorRepository.GetById(id);

            if (proveedor == null)
            {
                throw new Exception("Proveedor no encontrado.");
            }

            if (_proveedorRepository.ExisteEnOrdenCompra(id))
            {
                throw new InvalidOperationException(
                    "No se puede eliminar el proveedor porque está registrado en una orden de compra.");
            }

            _proveedorRepository.Delete(id);
        }
    }
}
