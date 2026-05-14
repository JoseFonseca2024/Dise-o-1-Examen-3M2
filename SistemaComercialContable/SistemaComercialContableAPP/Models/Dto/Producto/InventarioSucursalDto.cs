namespace SistemaComercialContableAPP.Models.Dto.Producto
{
    public class InventarioSucursalDto
    {
        public int InventarioSucursalID { get; set; }

        public int SucursalID { get; set; }

        public int ProductoID { get; set; }

        public string CodigoProducto { get; set; } = string.Empty;

        public string NombreProducto { get; set; } = string.Empty;

        public decimal Precio { get; set; }

        public decimal CostoPromedio { get; set; }

        public int StockActual { get; set; }

        public int StockMinimo { get; set; }

        public int? StockMaximo { get; set; }

        public DateTime FechaActualizacion { get; set; }
    }
}