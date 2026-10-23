using System;
using System.Collections.Generic;

namespace VANI.Models;

public partial class Proveedor
{
    public int IdProveedor { get; set; }

    public string Ruc { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Contacto { get; set; }

    public string? Telefono { get; set; }

    public string? Email { get; set; }

    public string? Direccion { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<OrdenCompra> OrdenCompras { get; set; } = new List<OrdenCompra>();
}
