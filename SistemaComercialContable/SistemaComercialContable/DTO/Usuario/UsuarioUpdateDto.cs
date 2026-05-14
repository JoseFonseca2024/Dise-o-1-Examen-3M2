using SistemaComercialContable.DTO.Perfiles;

namespace SistemaComercialContable.DTO.Usuario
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
