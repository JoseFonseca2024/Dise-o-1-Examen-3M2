using SistemaComercialContable.DTO.Inventario;

namespace SistemaComercialContable.DAO.Interfaces
{
    public interface IProductoDAO
    {
        Task<List<ProductoDto>> ListarProductosAsync(int empresaId);
        Task<bool> InsertarAsync(ProductoCreateDto dto);
        Task<bool> ActualizarAsync(int productoId, ProductoUpdateDto dto);
        Task<bool> EliminarLogicoAsync(int productoId);
        Task<List<InventarioSucursalDto>>
    ObtenerInventarioSucursalAsync(int sucursalId);

        Task<bool>
            InicializarStockAsync(InicializarStockDto dto);

        Task<bool>
            ActualizarStockConfigAsync(
                int sucursalId,
                int productoId,
                ActualizarStockConfigDto dto);
    }
}
