namespace SistemaComercialContable.DTO.Facturas
{
    public class DetalleFacturaDto
    {
        public int DetalleID { get; set; }
        public int ProductoID { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal SubtotalLinea { get; set; }
        public decimal TasaIVA { get; set; }
        public decimal MontoIVA { get; set; }
        public decimal TotalLinea { get; set; }
    }
}
