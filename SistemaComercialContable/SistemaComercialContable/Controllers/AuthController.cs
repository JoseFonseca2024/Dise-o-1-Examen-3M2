using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaComercialContable.DTO.Login;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            var (success, message, token, user) = await _authService.LoginAsync(dto);

            if (!success)
            {
                return Unauthorized(new { ok = false, message });
            }

            // Devolvemos el token y los datos básicos del usuario
            return Ok(new
            {
                ok = true,
                message,
                token,
                usuario = user
            });
        }

        [AllowAnonymous]
        [HttpPost("registrar-inicial")]
        public async Task<IActionResult> Registrar([FromBody] RegistroInicialDto dto)
        {
            var (success, message) = await _authService.RegistrarEmpresaInicialAsync(dto);

            if (!success)
                return BadRequest(new { message });

            return Ok(new { message });
        }
    }
}
