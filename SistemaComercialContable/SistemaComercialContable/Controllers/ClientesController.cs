using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaComercialContable.DTO;
using SistemaComercialContable.Services;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteService _clienteService;

        public ClientesController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [HttpGet("empresa/{empresaId}")]
        public async Task<IActionResult> GetClientes(int empresaId)
        {
            var clientes = await _clienteService.ListarClientesAsync(empresaId);
            return Ok(clientes);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ClienteCreateDto dto)
        {
            try
            {
                var success = await _clienteService.RegistrarClienteAsync(dto);
                return Ok(new { success = true, message = "Cliente registrado con éxito y cuenta contable creada." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] ClienteUpdateDto dto)
        {
            try
            {
                var success = await _clienteService.ActualizarClienteAsync(id, dto);
                return Ok(new { success = true, message = "Cliente actualizado correctamente." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _clienteService.DeshabilitarClienteAsync(id);
                return Ok(new { success = true, message = "Cliente y cuenta contable deshabilitados." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}