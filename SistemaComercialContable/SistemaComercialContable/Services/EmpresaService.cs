using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.DTO;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Services
{
    public class EmpresaService : IEmpresaService
    {
        private readonly IEmpresaDAO _empresaDao;
        public EmpresaService(IEmpresaDAO empresaDao) => _empresaDao = empresaDao;

        public async Task<EmpresaDto?> ObtenerEmpresaAsync(int empresaId)
            => await _empresaDao.ObtenerPorIdAsync(empresaId);

        public async Task<(bool Success, string Message)> ActualizarEmpresaAsync(int empresaId, EmpresaUpdateDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.NombreEmpresa) || string.IsNullOrWhiteSpace(dto.RUC))
                    return (false, "Nombre y RUC son obligatorios.");

                await _empresaDao.ActualizarAsync(empresaId, dto);
                return (true, "Datos de la empresa actualizados correctamente.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }
    }
}
