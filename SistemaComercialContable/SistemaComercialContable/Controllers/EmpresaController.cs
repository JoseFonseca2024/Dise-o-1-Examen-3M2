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
    public class EmpresaController : ControllerBase
    {
        private readonly IEmpresaService _empresaService;
        public EmpresaController(IEmpresaService empresaService) => _empresaService = empresaService;

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var empresaId = int.Parse(User.FindFirst("EmpresaID")?.Value!);
            var empresa = await _empresaService.ObtenerEmpresaAsync(empresaId);
            return empresa != null ? Ok(empresa) : NotFound();
        }

        [HttpPut]
        public async Task<IActionResult> Update(EmpresaUpdateDto dto)
        {
            var empresaId = int.Parse(User.FindFirst("EmpresaID")?.Value!);
            var (success, message) = await _empresaService.ActualizarEmpresaAsync(empresaId, dto);
            return success ? Ok(new { message }) : BadRequest(new { message });
        }
    }
}
