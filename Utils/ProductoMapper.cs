using VANI.Dto;
using VANI.Models;

namespace VANI.Utils
{
    public class ProductoMapper
    {
        public static ProductoDto ToDto(Producto p)
        {
            var inventario = p.Inventarios.FirstOrDefault();

            return new ProductoDto
            {
                IdProducto = p.IdProducto,
                Nombre = p.Nombre,
                Marca = p.Marca,
                Talla = p.Talla,
                Color = p.Color,
                PrecioVenta = p.PrecioVenta,
                Activo = p.Activo ?? true,
                StockMinimo = inventario?.StockMinimo ?? 0,
                StockActual = inventario?.Stock ?? 0
            };
        }

        public static Producto ToEntity(ProductoDto dto)
        {
            return new Producto
            {
                IdProducto = dto.IdProducto,
                Nombre = dto.Nombre,
                Marca = dto.Marca,
                Talla = dto.Talla,
                Color = dto.Color,
                PrecioVenta = dto.PrecioVenta,
                Activo = dto.Activo
            };
        }
    }
}