using SistemaComercialContable.DTO;

namespace SistemaComercialContable.DAO.Interfaces
{
    public interface IEmpresaDAO
    {
        Task<EmpresaDto?> ObtenerPorIdAsync(int empresaId);
        Task<bool> ActualizarAsync(int empresaId, EmpresaUpdateDto dto);
    }
}
