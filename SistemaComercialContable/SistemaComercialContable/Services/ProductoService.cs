using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.DTO.Inventario;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoDAO _productoDao;

        public ProductoService(IProductoDAO productoDao)
        {
            _productoDao = productoDao;
        }

        public async Task<List<ProductoDto>> ListarProductosPorEmpresaAsync(int empresaId)
        {
            try
            {
                return await _productoDao.ListarProductosAsync(empresaId);
            }
            catch (Exception)
            {
                return new List<ProductoDto>();
            }
        }

        public async Task<(bool Success, string Message)> RegistrarProductoAsync(ProductoCreateDto dto)
        {
            try
            {
                if (dto.Precio < 0) return (false, "El precio no puede ser negativo.");

                if (dto.CostoPromedio < 0)
                    return (false, "El costo promedio no puede ser negativo.");

                if (string.IsNullOrWhiteSpace(dto.NombreProducto)) return (false, "El nombre es requerido.");
                if (dto.EmpresaID <= 0) return (false, "El ID de empresa es obligatorio.");

                bool resultado = await _productoDao.InsertarAsync(dto);

                return resultado
                    ? (true, "Producto y subcuenta contable registrados exitosamente.")
                    : (false, "No se pudo registrar el producto.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> ActualizarProductoAsync(int productoId, ProductoUpdateDto dto)
        {
            try
            {
                bool res = await _productoDao.ActualizarAsync(productoId, dto);
                return res ? (true, "Producto actualizado.") : (false, "No se encontró el producto.");
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        public async Task<(bool Success, string Message)> EliminarProductoAsync(int productoId)
        {
            try
            {
                bool res = await _productoDao.EliminarLogicoAsync(productoId);
                return res ? (true, "Producto dado de baja.") : (false, "Error al eliminar.");
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        public async Task<List<InventarioSucursalDto>> ObtenerInventarioSucursalAsync(int sucursalId)
        {
            try
            {
                return await _productoDao
                    .ObtenerInventarioSucursalAsync(
                        sucursalId);
            }
            catch
            {
                return new List<InventarioSucursalDto>();
            }
        }

        public async Task<(bool Success, string Message)> InicializarStockAsync(
        InicializarStockDto dto)
        {
            try
            {
                if (dto.SucursalID <= 0)
                {
                    return
                    (
                        false,
                        "La sucursal es requerida."
                    );
                }

                if (dto.ProductoID <= 0)
                {
                    return
                    (
                        false,
                        "El producto es requerido."
                    );
                }

                if (dto.CantidadInicial <= 0)
                {
                    return
                    (
                        false,
                        "La cantidad inicial debe ser mayor a cero."
                    );
                }

                bool resultado =
                    await _productoDao
                    .InicializarStockAsync(dto);

                return resultado
                    ? (
                        true,
                        "Inventario inicializado correctamente."
                      )
                    : (
                        false,
                        "No se pudo inicializar el inventario."
                      );
            }
            catch (Exception ex)
            {
                return
                (
                    false,
                    ex.Message
                );
            }
        }

        public async Task<(bool Success, string Message)>
    ActualizarStockConfigAsync(
        int sucursalId,
        int productoId,
        ActualizarStockConfigDto dto)
        {
            try
            {
                if (sucursalId <= 0)
                {
                    return
                    (
                        false,
                        "Sucursal inválida."
                    );
                }

                if (productoId <= 0)
                {
                    return
                    (
                        false,
                        "Producto inválido."
                    );
                }

                if (dto.StockMinimo < 0)
                {
                    return
                    (
                        false,
                        "El stock mínimo no puede ser negativo."
                    );
                }

                if (
                    dto.StockMaximo.HasValue &&
                    dto.StockMaximo < dto.StockMinimo
                )
                {
                    return
                    (
                        false,
                        "El stock máximo no puede ser menor al mínimo."
                    );
                }

                bool resultado =
                    await _productoDao
                    .ActualizarStockConfigAsync(
                        sucursalId,
                        productoId,
                        dto);

                return resultado
                    ? (
                        true,
                        "Configuración de stock actualizada."
                      )
                    : (
                        false,
                        "No se pudo actualizar la configuración."
                      );
            }
            catch (Exception ex)
            {
                return
                (
                    false,
                    ex.Message
                );
            }
        }
    }
}
