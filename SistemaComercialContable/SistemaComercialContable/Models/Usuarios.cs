using System.ComponentModel.DataAnnotations;

namespace SistemaComercialContable.Models
{
    public class Usuarios
    {
        public int UsuarioID { get; set; }

        [Required]
        public int EmpresaID { get; set; }

        [Required]
        public int RolID { get; set; }

        [Required, StringLength(50)]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = string.Empty;

        public bool Estado { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public Empresas? Empresa { get; set; }
        public Roles? Rol { get; set; }
    }
}
