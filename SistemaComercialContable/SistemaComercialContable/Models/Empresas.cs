using System.ComponentModel.DataAnnotations;

namespace SistemaComercialContable.Models
{
    public class Empresas
    {
        public int EmpresaID { get; set; }

        [Required, StringLength(100)]
        public string NombreEmpresa { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string RUC { get; set; } = string.Empty;

        [StringLength(150)]
        public string? Direccion { get; set; }

        [StringLength(20)]
        public string? Telefono { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}
