using SistemaComercialContable.DTO.CatalogoCuentas;

namespace SistemaComercialContable.Services.Interfaces
{
    public interface ICatalogoService
    {
        Task<List<CatalogoCuentasDto>> ListarCatalogoAsync(int empresaId);
        Task<(bool Success, string Message, int NewId)> CrearCuentaAsync(CatalogoCuentaCreateDto dto);
        Task<(bool Success, string Message)> ActualizarNombreCuentaAsync(CatalogoCuentaUpdateDto dto);
    }
}
