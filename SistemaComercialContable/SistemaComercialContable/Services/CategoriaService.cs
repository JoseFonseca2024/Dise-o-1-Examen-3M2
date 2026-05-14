using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.DTO;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaDAO _categoriaDao;
        public CategoriaService(ICategoriaDAO categoriaDao) => _categoriaDao = categoriaDao;

        public async Task<List<CategoriaDto>> ListarCategoriasAsync(int empresaId)
        {
            return await _categoriaDao.ListarPorEmpresaAsync(empresaId);
        }

        public async Task<(bool Success, string Message)> RegistrarCategoriaAsync(CategoriaCreateDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.NombreCategoria))
                    return (false, "El nombre de la categoría es obligatorio.");

                bool res = await _categoriaDao.InsertarAsync(dto);
                return res ? (true, "Categoría creada.") : (false, "No se pudo crear la categoría.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> ActualizarCategoriaAsync(int id, CategoriaUpdateDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.NombreCategoria)) return (false, "El nombre es obligatorio.");
                bool res = await _categoriaDao.ActualizarAsync(id, dto);
                return res ? (true, "Categoría actualizada.") : (false, "No se encontró la categoría.");
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        public async Task<(bool Success, string Message)> EliminarCategoriaAsync(int id)
        {
            try
            {
                bool res = await _categoriaDao.EliminarAsync(id);
                return res ? (true, "Categoría eliminada.") : (false, "No se pudo eliminar.");
            }
            catch (Exception ex)
            {
                // SQL lanzará un error si hay productos usando esta categoría (FK constraint)
                return (false, $" {ex} No se puede eliminar: existen productos vinculados a esta categoría.");
            }
        }
    }
}
