using SistemaComercialContable.DTO;

namespace SistemaComercialContable.Services.Interfaces
{
    public interface ISucursalService
    {
        Task<List<SucursalDto>> ListarSucursalesAsync(int empresaId);
        Task<(bool Success, string Message)> InsertarAsync(SucursalCreateDto dto);
        Task<(bool Success, string Message)> ActualizarAsync(int sucursalId, int empresaId, SucursalUpdateDto dto);
        Task<(bool Success, string Message)> EliminarLogicoAsync(int sucursalId, int empresaId);
        Task<SucursalDto?> ObtenerSucursalUsuarioAsync(int usuarioId);
    }
}
