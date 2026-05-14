using SistemaComercialContableAPP.Models.Dto.Sucursal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Repository.Interfaces
{
    public interface ISucursalRepository
    {
        Task<List<SucursalDto>> ListarSucursalesAsync(int empresaId);
        Task<(bool Success, string Message)> InsertarAsync(SucursalCreateDto dto);
        Task<(bool Success, string Message)> ActualizarAsync(int id, SucursalUpdateDto dto);
        Task<(bool Success, string Message)> EliminarAsync(int id);
        Task<SucursalDto?> ObtenerSucursalUsuarioAsync(int usuarioId);
    }
}
