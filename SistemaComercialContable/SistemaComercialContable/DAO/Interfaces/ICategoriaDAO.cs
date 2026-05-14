using SistemaComercialContable.DTO;

namespace SistemaComercialContable.DAO.Interfaces
{
    public interface ICategoriaDAO
    {
        Task<List<CategoriaDto>> ListarPorEmpresaAsync(int empresaId);
        Task<bool> InsertarAsync(CategoriaCreateDto dto);
        Task<bool> ActualizarAsync(int categoriaId, CategoriaUpdateDto dto);
        Task<bool> EliminarAsync(int categoriaId);
    }
}
