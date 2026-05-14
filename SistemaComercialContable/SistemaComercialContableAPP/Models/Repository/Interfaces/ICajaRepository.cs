using SistemaComercialContableAPP.Models.Dto.Caja;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Repository.Interfaces
{
    public interface ICajaRepository
    {
        Task<List<CajaDto>> ObtenerCajasEmpresaAsync(int empresaId);


        Task<List<CajaDto>> ObtenerCajasSucursalAsync(int sucursalId);

        Task<(bool Success, string Message)> RegistrarCajaAsync(int empresaId, CajaCreateDto dto);

        Task<(bool Success, string Message)> ActualizarCajaAsync(int cajaId, CajaUpdateDto dto);

        Task<(bool Success, string Message)> DeshabilitarCajaAsync(int cajaId);
    }
}
