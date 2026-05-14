using SistemaComercialContableAPP.Models.Dto.Perfil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Dto.Usuario
{
    public class RegistroUsuarioDto
    {
        public UsuarioCreateDto Usuario { get; set; } = new();

        public PerfilCreateDto Perfil { get; set; } = new();

        public int EmpresaID { get; set; }

        public int RolID { get; set; }

        public int? SucursalID { get; set; }
    }
}
