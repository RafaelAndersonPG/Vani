namespace VANI.Dto
{
    public class OrdenCompraViewDto
    {
        public int IdOrden { get; set; }
        public string Proveedor { get; set; } = null!;
        public DateTime FechaOrden { get; set; }
        public decimal Total { get; set; }
        public int IdEstado { get; set; }
        public string? Observacion { get; set; }
        public List<OrdenCompraDetailDto> Detalles { get; set; } = new();
        public List<OrdenEstadoHistorialDto> Historial { get; set; } = new();
    }
}
