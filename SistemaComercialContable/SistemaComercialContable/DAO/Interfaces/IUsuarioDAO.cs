using SistemaComercialContable.DTO.Usuario;

namespace SistemaComercialContable.DAO.Interfaces
{
    public interface IUsuarioDAO
    {
        Task<bool> RegistrarUsuarioAsync(RegistroUsuarioDto dto);
        Task<List<UsuarioDto>> ObtenerUsuariosEmpresa(int empresaId);
        Task<UsuarioDetalleDto?> ObtenerDetalleUsuario(int usuarioId);
        Task<bool> ActualizarUsuarioAsync(int usuarioId, UsuarioUpdateDto dto);
        Task<bool> DeshabilitarUsuarioAsync(int usuarioId);
    }
}
