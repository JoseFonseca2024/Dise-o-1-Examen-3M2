using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.DTO.CatalogoCuentas;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Services
{
    public class CatalogoService : ICatalogoService
    {
        private readonly ICatalogoCuentasDAO _catalogoDao;

        public CatalogoService(ICatalogoCuentasDAO catalogoDao)
        {
            _catalogoDao = catalogoDao;
        }

        public async Task<List<CatalogoCuentasDto>> ListarCatalogoAsync(int empresaId)
        {
            try
            {
                return await _catalogoDao.ListarPorEmpresaAsync(empresaId);
            }
            catch (Exception ex)
            {
                // Log de error aquí
                return new List<CatalogoCuentasDto>();
            }
        }

        public async Task<(bool Success, string Message, int NewId)> CrearCuentaAsync(CatalogoCuentaCreateDto dto)
        {
            try
            {
                // Validaciones de negocio
                if (string.IsNullOrWhiteSpace(dto.NombreCuenta))
                    return (false, "El nombre de la cuenta es obligatorio.", 0);


                int idGenerado = await _catalogoDao.InsertarCuentaAsync(dto);

                if (idGenerado > 0)
                    return (true, "Cuenta creada exitosamente.", idGenerado);

                return (false, "No se pudo crear la cuenta.", 0);
            }
            catch (Exception ex)
            {
                // Captura el RAISERROR del SP
                return (false, ex.Message, 0);
            }
        }

        public async Task<(bool Success, string Message)> ActualizarNombreCuentaAsync(CatalogoCuentaUpdateDto dto)
        {
            try
            {
                if (dto.CuentaID <= 0)
                    return (false, "La cuenta es inválida.");

                if (string.IsNullOrWhiteSpace(dto.NombreCuenta))
                    return (false, "El nombre de la cuenta es obligatorio.");

                bool actualizado = await _catalogoDao.ActualizarNombreCuentaAsync(dto);

                if (actualizado)
                    return (true, "Cuenta actualizada exitosamente.");

                return (false, "No se pudo actualizar la cuenta.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
