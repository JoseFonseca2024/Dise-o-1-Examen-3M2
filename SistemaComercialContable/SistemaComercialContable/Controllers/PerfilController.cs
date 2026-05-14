using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaComercialContable.DTO.Perfiles;
using SistemaComercialContable.Services.Interfaces;
using System.Security.Claims;

namespace SistemaComercialContable.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PerfilController : ControllerBase
    {
        private readonly IPerfilService _perfilService;

        public PerfilController(IPerfilService perfilService)
        {
            _perfilService = perfilService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var perfil = await _perfilService.ObtenerPerfilAsync(userId);

            return perfil != null ? Ok(perfil) : NotFound();
        }

        [HttpPut]
        public async Task<IActionResult> Update(PerfilUpdateDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var (success, message) = await _perfilService.ActualizarPerfilAsync(userId, dto);

            return success ? Ok(new { message }) : BadRequest(new { message });
        }   
    }
}
