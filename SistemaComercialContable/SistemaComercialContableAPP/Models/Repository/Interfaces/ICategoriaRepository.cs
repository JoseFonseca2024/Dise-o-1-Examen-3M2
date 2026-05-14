using SistemaComercialContableAPP.Models.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Repository.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<List<CategoriaDto>> ListarCategoriasAsync(int empresaId);
        Task<(bool Success, string Message)> RegistrarCategoriaAsync(CategoriaCreateDto dto);
        Task<(bool Success, string Message)> ActualizarCategoriaAsync(int id, CategoriaUpdateDto dto);
        Task<(bool Success, string Message)> EliminarCategoriaAsync(int id);
    }
}
