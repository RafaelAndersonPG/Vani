namespace VANI.Dto
{
    public class ProveedorDto
    {
        public int IdProveedor { get; set; }
        public string RUC { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public string? Contacto { get; set; }
        public string? Telefono { get; set; }
        public string? Email { get; set; }
        public string? Direccion { get; set; }
        public bool Activo { get; set; } = true;
    }
}
