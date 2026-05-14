using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaComercialContable.DTO.AsientosContbales;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AsientosContablesController
        : ControllerBase
    {
        private readonly IAsientoContableService _service;

        public AsientosContablesController(
            IAsientoContableService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult>
        ObtenerAsientos(
            [FromQuery] int empresaId,
            [FromQuery] DateTime? desde,
            [FromQuery] DateTime? hasta)
        {
            var lista =
                await _service
                    .ObtenerAsientosAsync(
                        empresaId,
                        desde,
                        hasta);

            return Ok(lista);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] AsientoContableCreateDto dto)
        {
            // Nota: Con [ApiController], si el JSON está mal formado o faltan 
            // campos [Required], .NET responderá 400 automáticamente antes de entrar aquí.

            var resultado = await _service.CrearAsync(dto);

            if (!resultado.Success)
            {
                // Retornamos un objeto anónimo para que el cliente reciba un JSON claro
                return BadRequest(new
                {
                    success = false,
                    message = resultado.Message
                });
            }

            return Ok(new
            {
                success = true,
                message = resultado.Message,
                data = resultado.Data
            });
        }
    }
}
