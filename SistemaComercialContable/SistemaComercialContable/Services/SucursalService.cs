using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.DTO;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Services
{
    public class SucursalService : ISucursalService
    {
        private readonly ISucursalDAO _sucursalDao;

        public SucursalService(ISucursalDAO sucursalDao)
        {
            _sucursalDao = sucursalDao;
        }

        public async Task<List<SucursalDto>> ListarSucursalesAsync(int empresaId)
        {
            return await _sucursalDao.ListarSucursalesAsync(empresaId);
        }

        public async Task<(bool Success, string Message)> InsertarAsync(SucursalCreateDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.NombreSucursal))
                    return (false, "El nombre de la sucursal es obligatorio.");

                bool resultado = await _sucursalDao.InsertarAsync(dto);

                return resultado
                    ? (true, "Sucursal registrada exitosamente.")
                    : (false, "No se pudo registrar la sucursal.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> ActualizarAsync(int sucursalId, int empresaId, SucursalUpdateDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.NombreSucursal))
                    return (false, "El nombre de la sucursal no puede estar vacío.");

                bool resultado = await _sucursalDao.ActualizarAsync(sucursalId, empresaId, dto);

                return (true, "Proceso de actualización finalizado.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> EliminarLogicoAsync(int sucursalId, int empresaId)
        {
            try
            {
                bool resultado = await _sucursalDao.EliminarLogicoAsync(sucursalId, empresaId);

                return resultado
                    ? (true, "Sucursal eliminada correctamente.")
                    : (false, "No se pudo eliminar la sucursal o no pertenece a la empresa.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<SucursalDto?>ObtenerSucursalUsuarioAsync(int usuarioId)
        {
            return await _sucursalDao
                .ObtenerSucursalUsuarioAsync(usuarioId);
        }
    }
}
