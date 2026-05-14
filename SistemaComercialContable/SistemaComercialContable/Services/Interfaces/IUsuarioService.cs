using SistemaComercialContable.DTO.Usuario;

namespace SistemaComercialContable.Services.Interfaces
{
    public interface IUsuarioService
    {
        Task<List<UsuarioDto>> ObtenerUsuariosEmpresa(int empresaID);
        Task<UsuarioDetalleDto?> ObtenerDetalleUsuario(int usuarioId);
        Task<(bool Success, string Message)> RegistrarUsuarioAsync(RegistroUsuarioDto dto);
        Task<bool> ActualizarUsuarioAsync(int usuarioId, UsuarioUpdateDto dto);
        Task<bool> DeshabilitarUsuarioAsync(int usuarioId);
    }
}
