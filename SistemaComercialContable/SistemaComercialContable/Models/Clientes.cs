using System.ComponentModel.DataAnnotations;

namespace SistemaComercialContable.Models
{
    public class Clientes
    {
        public int ClienteID { get; set; }

        [Required]
        public int EmpresaID { get; set; }

        [Required]
        public int CuentaID { get; set; }

        [Required, StringLength(20)]
        public string CodigoCliente { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string NombreCliente { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Telefono { get; set; }

        public bool Estado { get; set; } = true;

        public Empresas? Empresa { get; set; }

        public CatalogoCuentas? Cuenta {  get; set; } 
    }
}
