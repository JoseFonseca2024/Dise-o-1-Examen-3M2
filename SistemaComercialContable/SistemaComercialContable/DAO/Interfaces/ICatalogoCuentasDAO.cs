using SistemaComercialContable.DTO.CatalogoCuentas;

namespace SistemaComercialContable.DAO.Interfaces
{
    public interface ICatalogoCuentasDAO
    {
        Task<List<CatalogoCuentasDto>> ListarPorEmpresaAsync(int empresaId);
        Task<int> InsertarCuentaAsync(CatalogoCuentaCreateDto dto);
        Task<bool> ActualizarNombreCuentaAsync(CatalogoCuentaUpdateDto dto);
    }
}
