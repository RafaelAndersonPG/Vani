namespace VANI.Models;

public partial class OrdenEstadoHistorial
{
    public int IdHistorial { get; set; }

    public int IdOrden { get; set; }

    public int IdEstado { get; set; }

    public DateTime? Fecha { get; set; }

    public virtual EstadoOrden IdEstadoNavigation { get; set; } = null!;

    public virtual OrdenCompra IdOrdenNavigation { get; set; } = null!;
}
