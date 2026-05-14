namespace SistemaComercialContable.DTO.Facturas
{
    public class FacturaCreateDto
    {
        public int SucursalID { get; set; }

        public int ClienteID { get; set; }

        public int TurnoID { get; set; }

        public decimal TasaIVA { get; set; } = 15;

        public string? Observacion { get; set; }

        public List<DetalleFacturaCreateDto> Detalles { get; set; } = [];
    }

}
