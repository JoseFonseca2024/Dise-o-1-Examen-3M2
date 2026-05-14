using SistemaComercialContable.DTO;

namespace SistemaComercialContable.Services.Interfaces
{
    public interface IEmpresaService
    {
        Task<EmpresaDto?> ObtenerEmpresaAsync(int empresaId);
        Task<(bool Success, string Message)> ActualizarEmpresaAsync(int empresaId, EmpresaUpdateDto dto);
    }
}
