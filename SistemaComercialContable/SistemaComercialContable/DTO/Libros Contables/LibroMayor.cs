namespace SistemaComercialContable.DTO.Libros_Contables
{
    public class LibroMayorDto
    {
        public int CuentaID { get; set; }
        public string NombreCuenta { get; set; } = string.Empty;

        public List<LibroMayorMovimientoDto> Movimientos { get; set; } = [];
    }

    public class LibroMayorMovimientoDto
    {
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public decimal Debe { get; set; }
        public decimal Haber { get; set; }
        public decimal Saldo { get; set; }
    }
}
