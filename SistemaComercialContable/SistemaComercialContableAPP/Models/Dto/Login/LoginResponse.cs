using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Dto.Login
{
    public class LoginResponse
    {
        public bool Ok { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public UsuarioDataResponse Usuario { get; set; } = null!;
    }

    public class UsuarioDataResponse
    {
        public int UsuarioID { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public int EmpresaID { get; set; }
    }
}
