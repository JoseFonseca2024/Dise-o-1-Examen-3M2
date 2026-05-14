using SistemaComercialContable.DTO;

namespace SistemaComercialContable.DAO.Interfaces
{
    public interface ISucursalDAO
    {
        Task<List<SucursalDto>> ListarSucursalesAsync(int empresaId);
        Task<bool> InsertarAsync(SucursalCreateDto dto);
        Task<bool> ActualizarAsync(int sucursalId, int empresaId, SucursalUpdateDto dto);
        Task<bool> EliminarLogicoAsync(int sucursalId, int empresaId);
        Task<SucursalDto?> ObtenerSucursalUsuarioAsync(int usuarioId);
    }
}
