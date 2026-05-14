using SistemaComercialContableAPP.Models.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Repository.Interfaces
{
    public interface IRolRepository
    {
        Task<List<RolesDto>> ObtenerRoles();
    }
}
