using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.DTO;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClientesDAO _clienteDAO;

        public ClienteService(IClientesDAO clienteDAO)
        {
            _clienteDAO = clienteDAO;
        }

        public async Task<List<ClienteDto>> ListarClientesAsync(int empresaId)
        {
            return await _clienteDAO.ListarClientesAsync(empresaId);
        }

        public async Task<bool> RegistrarClienteAsync(ClienteCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NombreCliente))
                throw new ArgumentException("El nombre del cliente es obligatorio.");

            if (string.IsNullOrWhiteSpace(dto.CodigoCliente))
                throw new ArgumentException("El código del cliente es obligatorio.");

            return await _clienteDAO.RegistrarClienteAsync(dto);
        }

        public async Task<bool> ActualizarClienteAsync(int clienteId, ClienteUpdateDto dto)
        {
            if (clienteId <= 0)
                throw new ArgumentException("El ID del cliente no es válido.");

            return await _clienteDAO.ActualizarClienteAsync(clienteId, dto);
        }

        public async Task<bool> DeshabilitarClienteAsync(int clienteId)
        {
            return await _clienteDAO.DeshabilitarClienteAsync(clienteId);
        }
    }
}
