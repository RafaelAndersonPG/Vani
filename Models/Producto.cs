using System;
using System.Collections.Generic;

namespace VANI.Models;

public partial class Producto
{
    public int IdProducto { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Marca { get; set; }

    public string? Talla { get; set; }

    public string? Color { get; set; }

    public decimal PrecioVenta { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Inventario> Inventarios { get; set; } = new List<Inventario>();

    public virtual ICollection<OrdenCompraDetalle> OrdenCompraDetalles { get; set; } = new List<OrdenCompraDetalle>();
}
