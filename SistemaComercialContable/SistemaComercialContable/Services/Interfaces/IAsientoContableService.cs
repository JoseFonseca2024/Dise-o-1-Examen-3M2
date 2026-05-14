using SistemaComercialContable.DTO.AsientosContbales;

namespace SistemaComercialContable.Services.Interfaces
{
    public interface IAsientoContableService
    {
        Task<List<AsientoContableDto>>
        ObtenerAsientosAsync(
            int empresaId,
            DateTime? desde,
            DateTime? hasta);

        Task<(bool Success, string Message,
            AsientoContableDto? Data)>
        CrearAsync(
            AsientoContableCreateDto dto);
    }
}
