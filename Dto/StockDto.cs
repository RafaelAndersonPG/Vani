namespace VANI.Dto
{
    public class StockControlDto
    {
        public int IdProducto { get; set; }

        public string NombreProducto { get; set; } = string.Empty;

        public string? Marca { get; set; }

        public string? Talla { get; set; }

        public string? Color { get; set; }

        public int StockActual { get; set; }

        public int StockMinimo { get; set; }

        public int ParesSolicitados { get; set; }

        public decimal CostoCompra { get; set; }

        public int StockFuturo
        {
            get
            {
                return StockActual + ParesSolicitados;
            }
        }
    }
}