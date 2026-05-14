using SistemaComercialContableAPP.Models.Dto.Producto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Repository.Interfaces
{
    public interface IProductoRepository
    {
        Task<List<ProductoDto>> ListarProductosPorEmpresaAsync(int empresaId);
        Task<(bool Success, string Message)> RegistrarProductoAsync(ProductoCreateDto dto);
        Task<(bool Success, string Message)> ActualizarProductoAsync(int id, ProductoUpdateDto dto);
        Task<(bool Success, string Message)> EliminarProductoAsync(int id);
        Task<List<InventarioSucursalDto>>
        ObtenerInventarioSucursalAsync(
            int sucursalId);

        Task<(bool Success, string Message)>
            InicializarStockProductoAsync(
                InicializarStockDto dto);

        Task<(bool Success, string Message)>
            ActualizarStockMinMaxAsync(
                ActualizarStockMinMaxDto dto);
    }
}
