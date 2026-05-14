using System.ComponentModel.DataAnnotations;

namespace SistemaComercialContable.Models
{
    public class Proveedores
    {
        public int ProveedorID { get; set; }

        [Required]
        public int EmpresaID { get; set; }

        [Required]
        public int CuentaID { get; set; }

        [Required, StringLength(20)]
        public string CodigoProveedor { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string NombreProveedor { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Telefono { get; set; }

        [EmailAddress, StringLength(100)]
        public string? Email { get; set; }

        [StringLength(150)]
        public string? Direccion { get; set; }

        public bool Estado { get; set; } = true;

        public Empresas? Empresa { get; set; }

        public CatalogoCuentas? Cuenta {  get; set; }
    }
}
