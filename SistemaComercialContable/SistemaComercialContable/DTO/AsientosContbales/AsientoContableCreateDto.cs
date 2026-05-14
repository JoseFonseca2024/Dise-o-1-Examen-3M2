namespace SistemaComercialContable.DTO.AsientosContbales
{
    public class AsientoContableCreateDto
    {
        public int EmpresaID { get; set; }

        public DateTime FechaAsiento { get; set; } = DateTime.Now;

        public string? Descripcion { get; set; }

        public List<DetalleAsientoCreateDto> Detalles { get; set; } = [];
    }
}
