using SistemaComercialContableAPP.Models.Dto.CatalogoCuenta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Repository.Interfaces
{
    public  interface ICatalogoRepository
    {
        Task<List<CatalogoCuentasDto>> ObtenerCatalogoAsync(int empresaId);
        Task<(bool Success, string Message)> GuardarCuentaAsync(CatalogoCuentaCreateDto dto);
        Task<(bool Success, string Message)> ActualizarCuentaAsync(CatalogoCuentaUpdateDto dto);
    }
}
