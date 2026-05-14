using SistemaComercialContable.DTO.Caja;

namespace SistemaComercialContable.Services.Interfaces
{
    public interface ICajaService
    {
        Task<List<CajaDto>> ObtenerCajasSucursalAsync(
            int sucursalId);

        Task<List<CajaDto>> ObtenerCajasEmpresaAsync(
            int empresaId);

        Task<(bool Success, string Message)>
            RegistrarCajaAsync(
                int empresaId,
                CajaCreateDto dto);

        Task<bool> ActualizarCajaAsync(
            int cajaId,
            CajaUpdateDto dto);

        Task<bool> DeshabilitarCajaAsync(
            int cajaId);
    }
}
