using System.ComponentModel.DataAnnotations;

namespace SistemaComercialContable.Models
{
    public class Cajas
    {
        public int CajaID { get; set; }
        [Required]
        public int CuentaID { get; set; }

        [Required]
        public int SucursalID { get; set; }

        [Required, StringLength(50)]
        public string NombreCaja { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal SaldoActual { get; set; }

        public bool Estado { get; set; } = true;

        public Sucursales? Sucursal { get; set; }
        public CatalogoCuentas? Cuenta { get; set; }
    }
}