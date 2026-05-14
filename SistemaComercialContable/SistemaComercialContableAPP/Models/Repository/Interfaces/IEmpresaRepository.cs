using SistemaComercialContableAPP.Models.Dto.Empresa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Repository.Interfaces
{
    public interface IEmpresaRepository
    {
        Task<EmpresaDto?> ObtenerDatosEmpresaAsync();
        Task<(bool Success, string Message)> ActualizarEmpresaAsync(EmpresaUpdateDto dto);
    }
}
