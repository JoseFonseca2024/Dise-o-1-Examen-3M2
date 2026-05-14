using System.ComponentModel.DataAnnotations;

namespace SistemaComercialContable.Models
{
    public class DetalleAsiento
    {
        public int DetalleID { get; set; }

        [Required]
        public int AsientoID { get; set; }

        [Required]
        public int CuentaID { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Debe { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Haber { get; set; }

        public AsientosContables? Asiento {  get; set; }
        public CatalogoCuentas? Cuenta {  get; set; }
    }
}
