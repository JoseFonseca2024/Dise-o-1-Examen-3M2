namespace SistemaComercialContable.DTO
{
    public class SucursalDto
    {
        public int SucursalID { get; set; }
        public int EmpresaID { get; set; }
        public string NombreSucursal { get; set; } = string.Empty;
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
        public bool Estado { get; set; }
    }

    public class SucursalCreateDto
    {
        public int EmpresaID { get; set; }

        public string NombreSucursal { get; set; } = string.Empty;

        public string? Direccion { get; set; }

        public string? Telefono { get; set; }
    }

    public class SucursalUpdateDto
    {
        public string NombreSucursal { get; set; } = string.Empty;

        public string? Direccion { get; set; }

        public string? Telefono { get; set; }

        public bool Estado { get; set; }
    }
}
