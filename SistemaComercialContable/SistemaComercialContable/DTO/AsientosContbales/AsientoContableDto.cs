namespace SistemaComercialContable.DTO.AsientosContbales
{
    public class AsientoContableDto
    {
        public int AsientoID { get; set; }

        public int EmpresaID { get; set; }

        public DateTime FechaAsiento { get; set; }

        public string? Descripcion { get; set; }

        public string Estado { get; set; } = string.Empty;

        public decimal TotalDebe { get; set; }

        public decimal TotalHaber { get; set; }

        public List<DetalleAsientoDto> Detalles { get; set; } = [];
    }
}
