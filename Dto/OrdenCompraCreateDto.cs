namespace VANI.Dto
{
    public class OrdenCompraCreateDto
    {
        public int IdProveedor { get; set; }
        public string? Observacion { get; set; }
        public List<OrdenCompraDetailDto> Detalles { get; set; } = new();
    }
}