using SistemaComercialContable.DTO.Perfiles;

namespace SistemaComercialContable.Services.Interfaces
{
    public interface IPerfilService
    {
        Task<PerfilDto?> ObtenerPerfilAsync(int usuarioId);
        Task<(bool Success, string Message)> ActualizarPerfilAsync(int usuarioId, PerfilUpdateDto dto);
    }
}
