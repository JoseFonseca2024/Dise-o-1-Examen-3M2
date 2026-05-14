using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Repository
{
    public interface IAsientoContableRepository
    {
        Task<List<AsientoContableDto>>
        ObtenerAsientosAsync(
            int empresaId,
            DateTime? desde = null,
            DateTime? hasta = null);

        Task<(bool Success,
            string Message,
            AsientoContableDto? Data)>
        CrearAsync(
            AsientoContableCreateDto dto);
    }
}
