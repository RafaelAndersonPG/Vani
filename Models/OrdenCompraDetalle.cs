namespace VANI.Models;

public partial class OrdenCompraDetalle
{
    public int IdDetalle { get; set; }

    public int IdOrden { get; set; }

    public int IdProducto { get; set; }

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal SubTotal { get; set; }

    public virtual OrdenCompra IdOrdenNavigation { get; set; } = null!;

    public virtual Producto IdProductoNavigation { get; set; } = null!;
}
