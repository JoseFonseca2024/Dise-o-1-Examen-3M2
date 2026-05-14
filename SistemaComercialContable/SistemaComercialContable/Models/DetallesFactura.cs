using System.ComponentModel.DataAnnotations;

namespace SistemaComercialContable.Models
{
    public class DetallesFactura
    {
        public int DetalleID { get; set; }

        [Required]
        public int FacturaID { get; set; }

        [Required]
        public int ProductoID { get; set; }

        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Precio { get; set; }

        [Range(0, double.MaxValue)]
        public decimal SubtotalLinea { get; set; }

        [Range(0, double.MaxValue)]
        public decimal TasaIVA { get; set; } = 15;

        [Range(0, double.MaxValue)]
        public decimal MontoIVA { get; set; }

        [Range(0, double.MaxValue)]
        public decimal TotalLinea { get; set; }

        public Facturas? Factura { get; set; }
        public Productos? Producto {  get; set; }
    }
}
