namespace SistemaComercialContableAPP.Models.Dto.Producto
{
    public class ActualizarStockMinMaxDto
    {
        public int ProductoID { get; set; }

        public int SucursalID { get; set; }

        public decimal StockMinimo { get; set; }

        public decimal? StockMaximo { get; set; }
    }
}