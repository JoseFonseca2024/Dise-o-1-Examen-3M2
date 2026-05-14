using SistemaComercialContableAPP.Models.Dto.Cliente;

namespace SistemaComercialContableAPP.Models.Repository.Interfaces
{
    public interface IClienteRepository
    {
        Task<List<ClienteDto>> GetClientesAsync(int empresaId);
        Task<(bool Success, string Message)> CreateAsync(ClienteCreateDto dto);
        Task<(bool Success, string Message)> UpdateAsync(int id, ClienteUpdateDto dto);
        Task<(bool Success, string Message)> DeleteAsync(int id);
    }
}