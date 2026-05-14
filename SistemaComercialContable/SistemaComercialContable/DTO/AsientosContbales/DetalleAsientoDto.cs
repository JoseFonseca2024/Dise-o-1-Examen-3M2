namespace SistemaComercialContable.DTO.AsientosContbales
{
    public class DetalleAsientoDto
    {
        public int DetalleID { get; set; }

        public int CuentaID { get; set; }

        public string CodigoCuenta { get; set; } = string.Empty;

        public string NombreCuenta { get; set; } = string.Empty;

        public decimal Debe { get; set; }

        public decimal Haber { get; set; }
    }
}