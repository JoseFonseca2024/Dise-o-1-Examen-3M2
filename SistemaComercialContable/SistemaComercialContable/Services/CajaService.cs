using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.DTO.Caja;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Services
{
    public class CajaService : ICajaService
    {
        private readonly ICajaDAO _cajaDao;

        public CajaService(ICajaDAO cajaDao)
        {
            _cajaDao = cajaDao;
        }

        public async Task<List<CajaDto>> ObtenerCajasSucursalAsync(int sucursalId)
        {
            return await _cajaDao
                .ObtenerCajasSucursalAsync(
                    sucursalId);
        }

        public async Task<List<CajaDto>> ObtenerCajasEmpresaAsync(int empresaId)
        {
            return await _cajaDao
                .ObtenerCajasEmpresaAsync(
                    empresaId);
        }

        public async Task<(bool Success, string Message)>
            RegistrarCajaAsync(
                int empresaId,
                CajaCreateDto dto)
        {
            try
            {
                var ok = await _cajaDao
                    .RegistrarCajaAsync(
                        empresaId,
                        dto);

                return (
                    ok,
                    "Caja registrada correctamente."
                );
            }
            catch (Exception ex)
            {
                return (
                    false,
                    ex.Message
                );
            }
        }

        public async Task<bool>
            ActualizarCajaAsync(
                int cajaId,
                CajaUpdateDto dto)
        {
            return await _cajaDao
                .ActualizarCajaAsync(
                    cajaId,
                    dto);
        }

        public async Task<bool>
            DeshabilitarCajaAsync(int cajaId)
        {
            return await _cajaDao
                .DeshabilitarCajaAsync(
                    cajaId);
        }
    }
}
