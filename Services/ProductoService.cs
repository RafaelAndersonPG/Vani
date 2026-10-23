using VANI.Dto;
using VANI.Models;
using VANI.Repositories.Interfaces;
using VANI.Services.Interfaces;
using VANI.Utils;

namespace VANI.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _repository;

        public ProductoService(IProductoRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<ProductoDto> GetAll()
        {
            return _repository.GetAll().Select(ProductoMapper.ToDto);
        }

        public ProductoDto GetById(int id)
        {
            return ProductoMapper.ToDto(_repository.GetById(id));
        }

        public void Save(ProductoDto dto)
        {
            if (dto.IdProducto == 0)
            {
                var producto = ProductoMapper.ToEntity(dto);

                producto.Inventarios.Add(new Inventario
                {
                    Stock = 0,
                    StockMinimo = dto.StockMinimo,
                    CostoCompra = 0
                });

                _repository.Add(producto);

                return;
            }

            var entity = _repository.GetById(dto.IdProducto);

            entity.Nombre = dto.Nombre;
            entity.Marca = dto.Marca;
            entity.Talla = dto.Talla;
            entity.Color = dto.Color;
            entity.PrecioVenta = dto.PrecioVenta;
            entity.Activo = dto.Activo;

            var inventario = entity.Inventarios.FirstOrDefault();

            if (inventario != null)
            {
                inventario.StockMinimo = dto.StockMinimo;
                inventario.CostoCompra = 0;
            }

            _repository.Update(entity);
        }
    }
}