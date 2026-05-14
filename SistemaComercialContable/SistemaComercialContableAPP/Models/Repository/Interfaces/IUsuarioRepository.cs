using SistemaComercialContableAPP.Models.Dto.Usuario;

namespace SistemaComercialContableAPP.Models.Repository.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<List<UsuarioDto>> ObtenerUsuarioEmpresa(int empresaId);
        Task<UsuarioDetalleDto?> ObtenerDetalleUsuario(int usuarioId);
        Task<(bool Success, string Message)> RegistrarUsuarioAsync(RegistroUsuarioDto dto);
        Task<(bool Success, string Message)> ActualizarUsuarioAsync(int usuarioId, UsuarioUpdateDto dto);
        Task<(bool Success, string Message)> DeshabilitarUsuarioAsync(int usuarioId);
    }
}