using System.ComponentModel.DataAnnotations;

namespace SistemaComercialContable.Models
{
    public class AsientosContables
    {
        public int AsientoID { get; set; }

        [Required]
        public int EmpresaID { get; set; }

        public DateTime FechaAsiento { get; set; } = DateTime.Now;

        [StringLength(150)]
        public string? Descripcion { get; set; }

        [Required, StringLength(20)]
        public string Estado { get; set; } = "BORRADOR";
        public Empresas? Empresa { get; set; }
    }
}
