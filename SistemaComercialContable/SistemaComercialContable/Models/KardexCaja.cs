using System.ComponentModel.DataAnnotations;

namespace SistemaComercialContable.Models
{
    public class KardexCaja
    {
        public int KardexCajaID { get; set; }

        [Required]
        public int CajaID { get; set; }

        [Required, StringLength(20)]
        public string TipoMovimiento { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue)]
        public decimal Monto { get; set; }

        [Range(0, double.MaxValue)]
        public decimal SaldoAnterior { get; set; }

        [Range(0, double.MaxValue)]
        public decimal SaldoNuevo { get; set; }

        public DateTime FechaMovimiento { get; set; } = DateTime.Now;

        [StringLength(150)]
        public string? Observacion { get; set; }
        public Cajas? Caja { get; set; }
    }
}
