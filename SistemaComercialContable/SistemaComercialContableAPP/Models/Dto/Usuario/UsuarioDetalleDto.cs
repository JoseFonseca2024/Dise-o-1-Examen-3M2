using SistemaComercialContableAPP.Models.Dto.Perfil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Dto.Usuario
{
    public class UsuarioDetalleDto
    {
        public UsuarioDto Usuario { get; set; } = new();

        public PerfilDto Perfil { get; set; } = new();

        public int? SucursalID { get; set; }
    }
}
