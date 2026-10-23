using System;
using System.Collections.Generic;

namespace VANI.Models;

public partial class Inventario
{
    public int IdInventario { get; set; }

    public int IdProducto { get; set; }

    public int? Stock { get; set; }

    public int? StockMinimo { get; set; }

    public decimal? CostoCompra { get; set; }

    public virtual Producto IdProductoNavigation { get; set; } = null!;
}
