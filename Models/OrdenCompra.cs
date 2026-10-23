namespace VANI.Models;

public partial class OrdenCompra
{
    public int IdOrden { get; set; }

    public int IdProveedor { get; set; }

    public int IdUsuario { get; set; }

    public DateTime? FechaOrden { get; set; }

    public decimal Total { get; set; }

    public int IdEstado { get; set; }

    public string? Observacion { get; set; }

    public virtual EstadoOrden IdEstadoNavigation { get; set; } = null!;

    public virtual Proveedor IdProveedorNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<OrdenCompraDetalle> OrdenCompraDetalles { get; set; } = new List<OrdenCompraDetalle>();

    public virtual ICollection<OrdenEstadoHistorial> OrdenEstadoHistorials { get; set; } = new List<OrdenEstadoHistorial>();
}
