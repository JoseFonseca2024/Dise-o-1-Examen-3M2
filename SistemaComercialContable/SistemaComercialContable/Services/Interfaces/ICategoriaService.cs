using SistemaComercialContable.DTO;

namespace SistemaComercialContable.Services.Interfaces
{
    public interface ICategoriaService
    {
        Task<List<CategoriaDto>> ListarCategoriasAsync(int empresaId);
        Task<(bool Success, string Message)> RegistrarCategoriaAsync(CategoriaCreateDto dto);
        Task<(bool Success, string Message)> ActualizarCategoriaAsync(int id, CategoriaUpdateDto dto);
        Task<(bool Success, string Message)> EliminarCategoriaAsync(int id);
    }
}
