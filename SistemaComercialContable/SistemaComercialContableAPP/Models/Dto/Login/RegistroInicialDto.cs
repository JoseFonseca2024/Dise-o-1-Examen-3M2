using SistemaComercialContableAPP.Models.Dto.Empresa;
using SistemaComercialContableAPP.Models.Dto.Perfil;
using SistemaComercialContableAPP.Models.Dto.Usuario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Dto.Login
{
    public class RegistroInicialDto
    {
        public EmpresaCreateDto Empresa { get; set; } = new();
        public UsuarioCreateDto Usuario { get; set; } = new();
        public PerfilCreateDto Perfil { get; set; } = new();
    }
}
