using System.ComponentModel.DataAnnotations;

namespace SistemaComercialContable.Models
{
    public class Sucursales
    {
        public int SucursalID { get; set; }

        [Required]
        public int EmpresaID { get; set; }

        [Required, StringLength(100)]
        public string NombreSucursal { get; set; } = string.Empty;

        [StringLength(150)]
        public string? Direccion { get; set; }

        [StringLength(20)]
        public string? Telefono { get; set; }

        public bool Estado { get; set; } = true;

        public Empresas? Empresa {  get; set; }
    }
}
