namespace VANI.Dto
{
    public class OrdenCompraListDto
    {
        public int IdOrden { get; set; }
        public string Proveedor { get; set; } = null!;
        public DateTime FechaOrden { get; set; }
        public decimal Total { get; set; }
        public int IdEstado { get; set; }
    }
}