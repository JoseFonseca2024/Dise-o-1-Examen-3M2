using SistemaComercialContableAPP.Models.Dto.Perfil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Dto.Usuario
{
    public class UsuarioUpdateDto
    {
        public int RolID { get; set; }

        public string NombreUsuario { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public int? SucursalID { get; set; }

        public PerfilUpdateDto Perfil { get; set; } = new();
    }
}
