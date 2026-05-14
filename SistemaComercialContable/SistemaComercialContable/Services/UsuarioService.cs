using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.DTO.Usuario;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioDAO _usuarioDao;

        public UsuarioService(IUsuarioDAO usuarioDAO)
        {
            _usuarioDao = usuarioDAO;
        }

        public async Task<List<UsuarioDto>> ObtenerUsuariosEmpresa (int empresaID)
        {
            try
            {
                return await _usuarioDao.ObtenerUsuariosEmpresa(empresaID);
            }
            catch (Exception)
            {
                return new List<UsuarioDto>();
            }
        }

        public async Task<UsuarioDetalleDto?> ObtenerDetalleUsuario(int usuarioId)
        {
            try
            {
                return await _usuarioDao.ObtenerDetalleUsuario(usuarioId);
            }
            catch
            {
                return null;
            }
        }

        public async Task<(bool Success, string Message)> RegistrarUsuarioAsync(RegistroUsuarioDto dto)
        {
            try
            {
                await _usuarioDao.RegistrarUsuarioAsync(dto);

                return (true, "Usuario registrado correctamente");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<bool> ActualizarUsuarioAsync(int usuarioId, UsuarioUpdateDto dto)
        {
            return await _usuarioDao
                .ActualizarUsuarioAsync(usuarioId, dto);
        }

        public async Task<bool> DeshabilitarUsuarioAsync(int usuarioId)
        {
            return await _usuarioDao
                .DeshabilitarUsuarioAsync(usuarioId);
        }
    }
}
