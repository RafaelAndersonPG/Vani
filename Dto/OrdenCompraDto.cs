namespace VANI.Dto
{
    public class OrdenCompraDto
    {
        public int IdOrden { get; set; }
        public int IdProveedor { get; set; }
        public string? Observacion { get; set; }
        public decimal Total { get; set; }
        public int IdEstado { get; set; }
        public List<OrdenCompraDetailDto> Detalles { get; set; } = new();
    }
}