using SistemaComercialContable.DTO;

namespace SistemaComercialContable.DAO.Interfaces
{
    public interface IClientesDAO
    {
        Task<List<ClienteDto>> ListarClientesAsync(int empresaId);
        Task<bool> RegistrarClienteAsync(ClienteCreateDto dto);
        Task<bool> ActualizarClienteAsync(int clienteId, ClienteUpdateDto dto);
        Task<bool> DeshabilitarClienteAsync(int clienteId);
    }
}
