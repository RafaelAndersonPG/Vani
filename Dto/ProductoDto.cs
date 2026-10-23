namespace VANI.Dto
{
    public class ProductoDto
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; } = null!;
        public string? Marca { get; set; }
        public string? Talla { get; set; }
        public string? Color { get; set; }
        public decimal PrecioVenta { get; set; }
        public bool Activo { get; set; } = true;
        public int StockMinimo { get; set; }
        public int StockActual { get; set; }
    }
}