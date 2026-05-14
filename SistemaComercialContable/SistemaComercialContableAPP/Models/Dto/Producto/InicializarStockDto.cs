namespace SistemaComercialContableAPP.Models.Dto.Producto
{
    public class InicializarStockDto
    {
        public int SucursalID { get; set; }

        public int ProductoID { get; set; }

        public int CantidadInicial { get; set; }

        public string? Observacion { get; set; }
    }
}