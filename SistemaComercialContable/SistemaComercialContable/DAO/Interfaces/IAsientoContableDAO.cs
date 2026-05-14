using SistemaComercialContable.DTO.AsientosContbales;

namespace SistemaComercialContable.DAO.Interfaces
{
    public interface IAsientoContableDAO
    {
        Task<List<AsientoContableDto>> ObtenerAsientosAsync(
            int empresaId,
            DateTime? desde,
            DateTime? hasta);

        Task<AsientoContableDto?> ObtenerPorIdAsync(
            int asientoId);

        Task<int> CrearAsync(
            AsientoContableCreateDto dto);
    }
}
