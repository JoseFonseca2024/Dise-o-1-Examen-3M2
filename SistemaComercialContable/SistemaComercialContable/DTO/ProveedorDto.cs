namespace SistemaComercialContable.DTO
{
    public class ProveedorDto
    {
        public int ProveedorID { get; set; }
        public int EmpresaID { get; set; }
        public int CuentaID { get; set; }
        public string CodigoProveedor { get; set; } = string.Empty;
        public string NombreProveedor { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Email { get; set; }
        public string? Direccion { get; set; }
        public bool Estado { get; set; }
    }
}
