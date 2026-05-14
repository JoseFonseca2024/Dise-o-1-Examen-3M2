using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.DTO.Perfiles;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Services
{
    public class PerfilService : IPerfilService
    {
        private readonly IPerfilDAO _perfilDao;

        public PerfilService(IPerfilDAO perfilDao)
        {
            _perfilDao = perfilDao;
        }

        public async Task<PerfilDto?> ObtenerPerfilAsync(int usuarioId)
        {
            return await _perfilDao.ObtenerPerfilAsync(usuarioId);
        }

        public async Task<(bool Success, string Message)> ActualizarPerfilAsync(int usuarioId, PerfilUpdateDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.PrimerNombre) || string.IsNullOrWhiteSpace(dto.PrimerApellido))
                {
                    return (false, "El primer nombre y el primer apellido son obligatorios.");
                }

                if (dto.Cedula?.Length > 16) // incluyendo guiones
                {
                    return (false, "La cédula no puede exceder los 14 caracteres.");
                }

                bool resultado = await _perfilDao.ActualizarPerfilAsync(usuarioId, dto);

                return (true, "Perfil procesado correctamente.");
            }
            catch (Exception ex)
            {
                return (false, $"Error al procesar la actualización: {ex.Message}");
            }
        }
    }
}
