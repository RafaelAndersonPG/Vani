namespace VANI.Dto
{
    public class OrdenCompraDetailDto
    {
        public int IdProducto { get; set; }
        public string? Producto { get; set; }
        public string? Talla { get; set; }
        public string? Color { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal SubTotal { get; set; }
    }
}