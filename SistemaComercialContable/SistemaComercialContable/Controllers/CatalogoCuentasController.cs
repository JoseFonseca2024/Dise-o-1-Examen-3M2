using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaComercialContable.DTO.CatalogoCuentas;
using SistemaComercialContable.Services;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CatalogoCuentasController : ControllerBase
    {
        private readonly ICatalogoService _service;

        public CatalogoCuentasController(ICatalogoService service)
        {
            _service = service;
        }

        // GET: api/CatalogoCuentas/empresa/5
        [HttpGet("empresa/{empresaId}")]
        public async Task<ActionResult<List<CatalogoCuentasDto>>> GetCatalogo(int empresaId)
        {
            var lista = await _service.ListarCatalogoAsync(empresaId);
            if (lista == null || !lista.Any())
                return NotFound(new { mensaje = "No se encontraron cuentas para esta empresa." });

            return Ok(lista);
        }

        // POST: api/CatalogoCuentas
        [HttpPost]
        public async Task<IActionResult> PostCuenta([FromBody] CatalogoCuentaCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.CrearCuentaAsync(dto);

            if (result.Success)
            {
                // Retornamos el ID y el objeto creado (puedes ajustar el retorno según necesites)
                return Ok(new { id = result.NewId, mensaje = result.Message });
            }

            return BadRequest(new { mensaje = result.Message });
        }

        // PUT: api/CatalogoCuentas
        [HttpPut]
        public async Task<IActionResult> PutCuenta([FromBody] CatalogoCuentaUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.ActualizarNombreCuentaAsync(dto);

            if (result.Success)
                return Ok(new { mensaje = result.Message });

            return BadRequest(new { mensaje = result.Message });
        }
    }
}
