namespace SistemaComercialContable.DTO.CatalogoCuentas
{
    public class CatalogoCuentaCreateDto
    {
        public int EmpresaID { get; set; }

        public string CodigoCuenta { get; set; } = string.Empty;

        public string NombreCuenta { get; set; } = string.Empty;

        public int TipoCuentaID { get; set; }

        public int? CuentaPadreID { get; set; }

        public int NivelCuenta { get; set; }

        public bool PermiteMovimiento { get; set; } = true;
    }
}
