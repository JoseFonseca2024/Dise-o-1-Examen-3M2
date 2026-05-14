using SistemaComercialContable.DTO.Inventario;

namespace SistemaComercialContable.Services.Interfaces
{
    public interface IProductoService
    {
        Task<(bool Success, string Message)> RegistrarProductoAsync(ProductoCreateDto dto);
        Task<List<ProductoDto>> ListarProductosPorEmpresaAsync(int empresaId);
        Task<(bool Success, string Message)> ActualizarProductoAsync(int productoId, ProductoUpdateDto dto);
        Task<(bool Success, string Message)> EliminarProductoAsync(int productoId);
        Task<List<InventarioSucursalDto>> ObtenerInventarioSucursalAsync(int sucursalId);
        Task<(bool Success, string Message)>InicializarStockAsync(InicializarStockDto dto);

        Task<(bool Success, string Message)> ActualizarStockConfigAsync(
                int sucursalId,
                int productoId,
                ActualizarStockConfigDto dto);
    }
}
