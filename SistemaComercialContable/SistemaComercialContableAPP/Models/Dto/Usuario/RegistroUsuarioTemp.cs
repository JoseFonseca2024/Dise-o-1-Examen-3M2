using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Dto.Usuario
{
    public class RegistroUsuarioTemp
    {
        // Usuario
        public string NombreUsuario { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Clave { get; set; } = string.Empty;

        // Empresa / rol
        public int EmpresaID { get; set; }

        public int RolID { get; set; }

        public int? SucursalID { get; set; }

        // Perfil
        public string PrimerNombre { get; set; } = string.Empty;

        public string SegundoNombre { get; set; } = string.Empty;

        public string PrimerApellido { get; set; } = string.Empty;

        public string SegundoApellido { get; set; } = string.Empty;

        public string? Cedula { get; set; }

        public string? Telefono { get; set; }

        public string? Direccion { get; set; }
    }
}
