using System.ComponentModel.DataAnnotations;

namespace SistemaComercialContable.Models
{
    public class KardexInventario
    {
        public int KardexID { get; set; }

        [Required]
        public int ProductoID { get; set; }

        [Required]
        public int SucursalID { get; set; }

        [Required, StringLength(20)]
        public string TipoMovimiento { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }

        [Range(0, int.MaxValue)]
        public int StockAnterior { get; set; }

        [Range(0, int.MaxValue)]
        public int StockNuevo { get; set; }

        [Range(0, double.MaxValue)]
        public decimal CostoUnitario { get; set; }

        [Range(0, double.MaxValue)]
        public decimal ValorMovimiento { get; set; }

        public int? AsientoID { get; set; }

        public DateTime FechaMovimiento { get; set; } = DateTime.Now;

        [StringLength(150)]
        public string? Observacion { get; set; }

        public Productos? Producto { get; set; }
        public Sucursales? Sucursal { get; set; }
    }
}
