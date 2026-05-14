using SistemaComercialContable.DTO.Perfiles;

namespace SistemaComercialContable.DTO.Usuario
{
    public class UsuarioDetalleDto
    {
        public UsuarioDto Usuario { get; set; } = new();

        public PerfilDto Perfil { get; set; } = new();

        public int? SucursalID { get; set; }
    }
}
