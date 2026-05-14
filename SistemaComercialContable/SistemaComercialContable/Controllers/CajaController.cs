using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaComercialContable.DTO.Caja;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CajaController : ControllerBase
    {
        private readonly ICajaService _cajaService;

        public CajaController(ICajaService cajaService)
        {
            _cajaService = cajaService;
        }

        [HttpPost]
        public async Task<IActionResult> RegistrarCaja(
            [FromQuery] int empresaId,
            [FromBody] CajaCreateDto dto)
        {
            var result = await _cajaService
                .RegistrarCajaAsync(
                    empresaId,
                    dto);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    ok = false,
                    message = result.Message
                });
            }

            return Ok(new
            {
                ok = true,
                message = result.Message
            });
        }

        [HttpGet("Sucursal/{sucursalId}")]
        public async Task<IActionResult>
            ObtenerCajasSucursal(int sucursalId)
        {
            var lista = await _cajaService
                .ObtenerCajasSucursalAsync(
                    sucursalId);

            return Ok(lista);
        }

        [HttpGet("Empresa/{empresaId}")]
        public async Task<IActionResult>
            ObtenerCajasEmpresa(int empresaId)
        {
            var lista = await _cajaService
                .ObtenerCajasEmpresaAsync(
                    empresaId);

            return Ok(lista);
        }

        [HttpPut("{cajaId}")]
        public async Task<IActionResult>
            ActualizarCaja(
                int cajaId,
                [FromBody] CajaUpdateDto dto)
        {
            var ok = await _cajaService
                .ActualizarCajaAsync(
                    cajaId,
                    dto);

            if (!ok)
            {
                return BadRequest(new
                {
                    ok = false,
                    message = "No se pudo actualizar la caja."
                });
            }

            return Ok(new
            {
                ok = true,
                message = "Caja actualizada correctamente."
            });
        }

        [HttpDelete("{cajaId}")]
        public async Task<IActionResult>
            DeshabilitarCaja(int cajaId)
        {
            var ok = await _cajaService
                .DeshabilitarCajaAsync(
                    cajaId);

            if (!ok)
            {
                return BadRequest(new
                {
                    ok = false,
                    message = "No se pudo deshabilitar la caja."
                });
            }

            return Ok(new
            {
                ok = true,
                message = "Caja deshabilitada correctamente."
            });
        }
    }
}
