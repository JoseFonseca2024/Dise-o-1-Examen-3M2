namespace SistemaComercialContable.DTO
{
    public class EmpresaDto
    {
        public int EmpresaID { get; set; }
        public string NombreEmpresa { get; set; } = string.Empty;
        public string RUC { get; set; } = string.Empty;
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
        public DateTime FechaCreacion { get; set; }
    }

    public class EmpresaCreateDto
    {
        public string NombreEmpresa { get; set; } = string.Empty;

        public string RUC { get; set; } = string.Empty;

        public string? Direccion { get; set; }

        public string? Telefono { get; set; }
    }

    public class EmpresaUpdateDto
    {
        public string NombreEmpresa { get; set; } = string.Empty;

        public string RUC { get; set; } = string.Empty;

        public string? Direccion { get; set; }

        public string? Telefono { get; set; }
    }
}
