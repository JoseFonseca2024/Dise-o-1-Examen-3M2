using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaComercialContable.DTO.Inventario;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   // [Authorize] 
    public class ProductosController : ControllerBase
    {
        private readonly IProductoService _productoService;

        public ProductosController(IProductoService productoService)
        {
            _productoService = productoService;
        }

        [HttpGet("empresa/{empresaId}")]
        public async Task<IActionResult> GetProductos(int empresaId)
        {
            var productos = await _productoService.ListarProductosPorEmpresaAsync(empresaId);
            return Ok(productos);
        }

        [HttpPost]
        public async Task<IActionResult> PostProducto([FromBody] ProductoCreateDto dto)
        {
            if (dto == null) return BadRequest("Datos del producto no válidos.");

            var (success, message) = await _productoService.RegistrarProductoAsync(dto);

            if (success)
                return Ok(new { message });

            return BadRequest(new { message });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutProducto(int id, [FromBody] ProductoUpdateDto dto)
        {
            var (success, message) = await _productoService.ActualizarProductoAsync(id, dto);
            return success ? Ok(new { message }) : BadRequest(new { message });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProducto(int id)
        {
            var (success, message) = await _productoService.EliminarProductoAsync(id);
            return success ? Ok(new { message }) : BadRequest(new { message });
        }

        [HttpGet("inventario/sucursal/{sucursalId}")]
        public async Task<IActionResult>
        ObtenerInventarioSucursal(
            int sucursalId)
        {
            var lista =
                await _productoService
                .ObtenerInventarioSucursalAsync(
                    sucursalId);

            return Ok(lista);
        }

        [HttpPost("inventario/inicializar")]
        public async Task<IActionResult>
        InicializarStock(
            [FromBody]
            InicializarStockDto dto)
        {
            var resultado =
                await _productoService
                .InicializarStockAsync(dto);

            if (!resultado.Success)
                return BadRequest(resultado);

            return Ok(resultado);
        }

        [HttpPut(
        "inventario/config-stock/" +
        "{sucursalId}/{productoId}"
    )]
        public async Task<IActionResult>
        ActualizarConfigStock(
            int sucursalId,
            int productoId,
            [FromBody]
            ActualizarStockConfigDto dto)
        {
            var resultado =
                await _productoService
                .ActualizarStockConfigAsync(
                    sucursalId,
                    productoId,
                    dto);

            if (!resultado.Success)
                return BadRequest(resultado);

            return Ok(resultado);
        }
    }
}
