using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaComercialContable.DTO.Usuario;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
//[Authorize]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet("empresa/{empresaId}")]
        public async Task<IActionResult> ObtenerUsuariosEmpresa(int empresaId)
        {
            var usuarios = await _usuarioService.ObtenerUsuariosEmpresa(empresaId);
            return Ok(usuarios);
        }

        [HttpGet("detalle/{usuarioId}")]
        public async Task<IActionResult> ObtenerDetalleUsuario(int usuarioId)
        {
            var usuario = await _usuarioService.ObtenerDetalleUsuario(usuarioId);

            if (usuario == null)
                return NotFound();

            return Ok(usuario);
        }


        [HttpPost]
        public async Task<IActionResult> RegistrarUsuario([FromBody] RegistroUsuarioDto dto)
        {
            var result = await _usuarioService.RegistrarUsuarioAsync(dto);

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

        [HttpPut("{usuarioId}")]
        public async Task<IActionResult> ActualizarUsuario(int usuarioId, [FromBody] UsuarioUpdateDto dto)
        {
            var ok = await _usuarioService
                .ActualizarUsuarioAsync(usuarioId, dto);

            if (!ok)
                return BadRequest();

            return Ok(new
            {
                ok = true,
                message = "Usuario actualizado."
            });
        }

        [HttpDelete("{usuarioId}")]
        public async Task<IActionResult> DeshabilitarUsuario(int usuarioId)
        {
            var ok = await _usuarioService
                .DeshabilitarUsuarioAsync(usuarioId);

            if (!ok)
                return BadRequest();

            return Ok(new
            {
                ok = true,
                message = "Usuario deshabilitado."
            });
        }
    }
}
