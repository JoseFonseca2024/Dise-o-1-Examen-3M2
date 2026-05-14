using System.ComponentModel.DataAnnotations;

namespace SistemaComercialContable.Models
{
    public class Roles
    {
        public int RolID { get; set; }

        [Required, StringLength(50)]
        public string NombreRol { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Descripcion { get; set; }
    }
}
