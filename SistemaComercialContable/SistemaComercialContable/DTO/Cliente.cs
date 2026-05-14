namespace SistemaComercialContable.DTO
{
    public class ClienteDto
    {
        public int ClienteID { get; set; }
        public int EmpresaID { get; set; }
        public int CuentaID { get; set; }
        public string CodigoCliente { get; set; } = string.Empty;
        public string NombreCliente { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public bool Estado { get; set; }
    }

    public class ClienteCreateDto
    {
        public int EmpresaID { get; set; }

        public string CodigoCliente { get; set; } = string.Empty;

        public string NombreCliente { get; set; } = string.Empty;

        public string? Telefono { get; set; }
    }

    public class ClienteUpdateDto
    {
        public string CodigoCliente { get; set; } = string.Empty;

        public string NombreCliente { get; set; } = string.Empty;

        public string? Telefono { get; set; }
    }
}
