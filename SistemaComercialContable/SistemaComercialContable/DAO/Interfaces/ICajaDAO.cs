using SistemaComercialContable.DTO.Caja;

namespace SistemaComercialContable.DAO.Interfaces
{
    public interface ICajaDAO
    {
        Task<bool> RegistrarCajaAsync(
            int empresaId,
            CajaCreateDto dto);

        Task<List<CajaDto>> ObtenerCajasSucursalAsync(
            int sucursalId);

        Task<List<CajaDto>> ObtenerCajasEmpresaAsync(
            int empresaId);

        Task<bool> ActualizarCajaAsync(
        int cajaId,
        CajaUpdateDto dto);

        Task<bool> DeshabilitarCajaAsync(
            int cajaId);
    }
}
