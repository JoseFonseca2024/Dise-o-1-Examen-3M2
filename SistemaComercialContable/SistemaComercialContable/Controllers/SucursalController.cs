using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaComercialContable.DTO;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SucursalController : ControllerBase
    {
        private readonly ISucursalService _sucursalService;

        public SucursalController(ISucursalService sucursalService)
        {
            _sucursalService = sucursalService;
        }

        [HttpGet("empresa/{empresaId}")]
        public async Task<IActionResult> Listar(int empresaId)
        {
            var sucursales = await _sucursalService.ListarSucursalesAsync(empresaId);

            return Ok(sucursales);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] SucursalCreateDto dto)
        {
            var empresaIdClaim = User.FindFirst("EmpresaID")?.Value;
            if (empresaIdClaim == null) return Unauthorized();

            // Forzamos que la sucursal se cree para la empresa del usuario logueado
            dto.EmpresaID = int.Parse(empresaIdClaim);

            var (success, message) = await _sucursalService.InsertarAsync(dto);

            return success ? Ok(new { message }) : BadRequest(new { message });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] SucursalUpdateDto dto)
        {
            var empresaIdClaim = User.FindFirst("EmpresaID")?.Value;
            if (empresaIdClaim == null) return Unauthorized();

            int empresaId = int.Parse(empresaIdClaim);

            var (success, message) = await _sucursalService.ActualizarAsync(id, empresaId, dto);

            return success ? Ok(new { message }) : BadRequest(new { message });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var empresaIdClaim = User.FindFirst("EmpresaID")?.Value;
            if (empresaIdClaim == null) return Unauthorized();

            int empresaId = int.Parse(empresaIdClaim);

            var (success, message) = await _sucursalService.EliminarLogicoAsync(id, empresaId);

            return success ? Ok(new { message }) : BadRequest(new { message });
        }

        [HttpGet("usuario/{usuarioId}")]
        public async Task<IActionResult>ObtenerSucursalUsuario(int usuarioId)
        {
            var sucursal =
                await _sucursalService
                    .ObtenerSucursalUsuarioAsync(usuarioId);

            if (sucursal == null)
            {
                return NotFound(new
                {
                    message =
                        "El usuario no tiene sucursal asignada."
                });
            }

            return Ok(sucursal);
        }
    }
}
