using SistemaComercialContable.DTO.Perfiles;
using SistemaComercialContable.DTO.Usuario;

namespace SistemaComercialContable.DTO.Login
{
    public class RegistroInicialDto
    {
        public EmpresaCreateDto Empresa { get; set; } = new();

        public UsuarioCreateDto Usuario { get; set; } = new();

        public PerfilCreateDto Perfil { get; set; } = new();
    }
}
