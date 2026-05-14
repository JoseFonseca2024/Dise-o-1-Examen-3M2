using SistemaComercialContableAPP.Models.Dto.LibrosContables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Repository.Interfaces
{
    public interface ILibrosContablesRepository
    {
        Task<List<LibroDiarioDto>> ObtenerLibroDiario(DateTime? desde, DateTime? hasta);
        Task<List<LibroMayorDto>> ObtenerLibroMayor(DateTime? desde, DateTime? hasta);
    }
}
