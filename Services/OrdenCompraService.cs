using VANI.Dto;
using VANI.Enums;
using VANI.Models;
using VANI.Repositories;
using VANI.Repositories.Interfaces;
using VANI.Services.Interfaces;

namespace VANI.Services
{
    public class OrdenCompraService : IOrdenCompraService
    {
        private readonly IOrdenCompraRepository _repository;

        private readonly IInventarioRepository _inventarioRepository;

        public OrdenCompraService(IOrdenCompraRepository repository, IInventarioRepository inventarioRepository)
        {
            _repository = repository;
            _inventarioRepository = inventarioRepository;
        }

        public IEnumerable<OrdenCompraListDto> GetAll()
        {
            return _repository.GetAll()
                .Select(x => new OrdenCompraListDto
                {
                    IdOrden = x.IdOrden,
                    Proveedor = x.IdProveedorNavigation.Nombre,
                    FechaOrden = x.FechaOrden ?? DateTime.Now,
                    Total = x.Total,
                    IdEstado = x.IdEstado
                });
        }

        public OrdenCompraViewDto GetById(int id)
        {
            var orden = _repository.GetById(id);

            return new OrdenCompraViewDto
            {
                IdOrden = orden.IdOrden,
                Proveedor = orden.IdProveedorNavigation.Nombre,
                FechaOrden = orden.FechaOrden ?? DateTime.Now,
                Total = orden.Total,
                IdEstado = orden.IdEstado,
                Observacion = orden.Observacion,

                Detalles = orden.OrdenCompraDetalles
                    .Select(d => new OrdenCompraDetailDto
                    {
                        IdProducto = d.IdProducto,
                        Producto = d.IdProductoNavigation.Nombre,
                        Talla = d.IdProductoNavigation?.Talla ?? "",
                        Color = d.IdProductoNavigation?.Color ?? "",
                        Cantidad = d.Cantidad,
                        PrecioUnitario = d.PrecioUnitario,
                        SubTotal = d.SubTotal
                    }).ToList(),

                Historial = orden.OrdenEstadoHistorials
                    .Select(h => new OrdenEstadoHistorialDto
                    {
                        IdEstado = h.IdEstado,

                        Fecha = h.Fecha ?? DateTime.Now
                    }).ToList()
            };
        }

        public void GenerarOrden(OrdenCompraCreateDto dto, int userId)
        {
            if (dto.Detalles == null || !dto.Detalles.Any())
                throw new Exception("Debe agregar al menos un producto.");

            foreach (var d in dto.Detalles)
            {
                if (d.Cantidad <= 0)
                    throw new Exception("La cantidad debe ser mayor a 0.");

                if (d.PrecioUnitario <= 0)
                    throw new Exception("El precio debe ser mayor a 0.");

                if (d.IdProducto <= 0)
                    throw new Exception("Producto inválido.");
            }

            decimal total = dto.Detalles.Sum(x => x.Cantidad * x.PrecioUnitario);

            var orden = new OrdenCompra
            {
                IdProveedor = dto.IdProveedor,
                IdUsuario = userId,
                FechaOrden = DateTime.Now,
                Observacion = dto.Observacion,
                Total = total,
                IdEstado = (int)EstadoOrdenCompraEnum.Generada,

                OrdenCompraDetalles = dto.Detalles.Select(d =>
                    new OrdenCompraDetalle
                    {
                        IdProducto = d.IdProducto,
                        Cantidad = d.Cantidad,
                        PrecioUnitario = d.PrecioUnitario,
                        SubTotal = d.Cantidad * d.PrecioUnitario
                    }).ToList()
            };

            orden.OrdenEstadoHistorials.Add(
                new OrdenEstadoHistorial
                {
                    IdEstado = (int)EstadoOrdenCompraEnum.Generada,
                    Fecha = DateTime.Now
                });

            _repository.Add(orden);
        }

        public void AprobarOrden(int idOrden)
        {
            var orden = _repository.GetById(idOrden);

            orden.IdEstado = (int) EstadoOrdenCompraEnum.Aprobada;

            orden.OrdenEstadoHistorials.Add(
                new OrdenEstadoHistorial
                {
                    IdEstado = (int) EstadoOrdenCompraEnum.Aprobada,
                    Fecha = DateTime.Now
                });

            _repository.Update(orden);
        }

        public void RecibirOrden(int idOrden)
        {
            var orden = _repository.GetById(idOrden);

            foreach (var item in orden.OrdenCompraDetalles)
            {
                _inventarioRepository.AumentarStock(
                    item.IdProducto,
                    item.Cantidad,
                    item.PrecioUnitario
                );
            }

            orden.IdEstado = (int)EstadoOrdenCompraEnum.Recibida;

            orden.OrdenEstadoHistorials.Add(
                new OrdenEstadoHistorial
                {
                    IdEstado = (int)EstadoOrdenCompraEnum.Recibida,
                    Fecha = DateTime.Now
                });

            _repository.Update(orden);
        }

        public void RechazarOrden(int idOrden)
        {
            var orden = _repository.GetById(idOrden);

            if (orden == null)
                throw new Exception("Orden no encontrada.");

            if (orden.IdEstado == (int)EstadoOrdenCompraEnum.Recibida)
                throw new Exception("No se puede rechazar una orden ya recibida.");

            orden.IdEstado = (int)EstadoOrdenCompraEnum.Rechazada;

            orden.OrdenEstadoHistorials.Add(
                new OrdenEstadoHistorial
                {
                    IdEstado = (int)EstadoOrdenCompraEnum.Rechazada,
                    Fecha = DateTime.Now
                });

            _repository.Update(orden);
        }
    }
}