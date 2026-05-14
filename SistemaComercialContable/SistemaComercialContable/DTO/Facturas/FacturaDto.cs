namespace SistemaComercialContable.DTO.Facturas
{
    public class FacturaDto
    {
        public int FacturaID { get; set; }
        public int SucursalID { get; set; }
        public int ClienteID { get; set; }
        public int TurnoID { get; set; }
        public DateTime FechaFactura { get; set; }
        public decimal TasaIVA { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string? Observacion { get; set; }
        public List<DetalleFacturaDto> Detalles { get; set; } = [];
    }
}
