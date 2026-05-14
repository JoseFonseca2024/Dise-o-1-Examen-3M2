using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaComercialContable.Services;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibrosContablesController : ControllerBase
    {
        private readonly ILibrosContablesService _service;

        public LibrosContablesController(ILibrosContablesService service)
        {
            _service = service;
        }

        [HttpGet("diario")]
        public async Task<IActionResult> GetDiario(DateTime? desde, DateTime? hasta)
        {
            var data = await _service.ObtenerLibroDiario(desde, hasta);
            return Ok(data);
        }

        [HttpGet("mayor")]
        public async Task<IActionResult> GetMayor(DateTime? desde, DateTime? hasta)
        {
            var data = await _service.ObtenerLibroMayor(desde, hasta);
            return Ok(data);
        }
    }
}
