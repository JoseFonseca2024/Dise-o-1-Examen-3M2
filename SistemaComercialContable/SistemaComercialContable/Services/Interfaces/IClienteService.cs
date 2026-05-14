using SistemaComercialContable.DTO;
using SistemaComercialContable.DTO.Caja;

namespace SistemaComercialContable.Services.Interfaces
{
    public interface IClienteService
    {
        Task<List<ClienteDto>> ListarClientesAsync(int empresaId);
        Task<bool> RegistrarClienteAsync(ClienteCreateDto dto);
        Task<bool> ActualizarClienteAsync(int clienteId, ClienteUpdateDto dto);
        Task<bool> DeshabilitarClienteAsync(int clienteId);
    }
}
