namespace SistemaComercialContable.DTO.Libros_Contables
{
    public class LibroDiarioDto
    {
        public int AsientoID { get; set; }
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; } = string.Empty;

        public List<LibroDiarioDetalleDto> Detalles { get; set; } = [];
    }

    public class LibroDiarioDetalleDto
    {
        public string NombreCuenta { get; set; } = string.Empty;
        public decimal Debe { get; set; }
        public decimal Haber { get; set; }
    }
}
