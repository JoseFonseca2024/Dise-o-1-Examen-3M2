using SistemaComercialContableAPP.Models.Dto.Perfil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Repository.Interfaces
{
    public interface IPerfilRepository
    {
        Task<PerfilDto?> ObtenerPerfilAsync();
        Task<(bool Success, string Message)> ActualizarPerfilAsync(PerfilUpdateDto dto);
    }
}
