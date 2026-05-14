using SistemaComercialContable.DTO.Perfiles;

namespace SistemaComercialContable.DTO.Usuario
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
