using System.ComponentModel.DataAnnotations;

namespace SistemaComercialContable.Models
{
    public class CatalogoCuentas
    {
        public int CuentaID { get; set; }

        [Required]
        public int EmpresaID { get; set; }

        [Required, StringLength(20)]
        public string CodigoCuenta { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string NombreCuenta { get; set; } = string.Empty;

        [Required]
        public int TipoCuentaID { get; set; }

        public int? CuentaPadreID { get; set; }

        [Range(1, int.MaxValue)]
        public int NivelCuenta { get; set; }

        public bool PermiteMovimiento { get; set; } = true;

        public bool Estado { get; set; } = true;

        public Empresas? Empresa {  get; set; }
        public TipoCuenta? TipoCuenta { get; set; }
        public CatalogoCuentas? CuentaPadre {  get; set; }
    }
}
