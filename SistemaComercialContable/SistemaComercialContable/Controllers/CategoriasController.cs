using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaComercialContable.DTO;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;
        public CategoriasController(ICategoriaService categoriaService) => _categoriaService = categoriaService;

        [HttpGet("empresa/{empresaId}")]
        public async Task<IActionResult> GetByEmpresa(int empresaId)
        {
            var lista = await _categoriaService.ListarCategoriasAsync(empresaId);
            return Ok(lista);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CategoriaCreateDto dto)
        {
            var (success, message) = await _categoriaService.RegistrarCategoriaAsync(dto);
            return success ? Ok(new { message }) : BadRequest(new { message });
        }

        // PUT: api/categorias/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] CategoriaUpdateDto dto)
        {
            var (success, message) = await _categoriaService.ActualizarCategoriaAsync(id, dto);
            return success ? Ok(new { message }) : BadRequest(new { message });
        }

        // DELETE: api/categorias/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var (success, message) = await _categoriaService.EliminarCategoriaAsync(id);
            return success ? Ok(new { message }) : BadRequest(new { message });
        }
    }
}
