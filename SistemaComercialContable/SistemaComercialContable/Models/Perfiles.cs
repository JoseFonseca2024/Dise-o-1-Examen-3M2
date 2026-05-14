using System.ComponentModel.DataAnnotations;

namespace SistemaComercialContable.Models
{
    public class Perfiles
    {
        public int PerfilID { get; set; }

        [Required]
        public int UsuarioID { get; set; }

        [Required, StringLength(50)]
        public string PrimerNombre { get; set; } = string.Empty;
        [StringLength(50)]
        public string SegundoNombre { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string PrimerApellido { get; set; } = string.Empty;
        [StringLength(50)]
        public string SegundoApellido { get; set; } = string.Empty;

        [StringLength(25)]
        public string? Cedula { get; set; }

        [StringLength(20)]
        public string? Telefono { get; set; }

        [StringLength(150)]
        public string? Direccion { get; set; }
        public Usuarios? Usuario { get; set; }
    }
}
