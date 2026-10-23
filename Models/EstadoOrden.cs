using System;
using System.Collections.Generic;

namespace VANI.Models;

public partial class EstadoOrden
{
    public int IdEstado { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<OrdenCompra> OrdenCompras { get; set; } = new List<OrdenCompra>();

    public virtual ICollection<OrdenEstadoHistorial> OrdenEstadoHistorials { get; set; } = new List<OrdenEstadoHistorial>();
}
