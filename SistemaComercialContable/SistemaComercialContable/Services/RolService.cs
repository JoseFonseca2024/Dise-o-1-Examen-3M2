using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.DTO;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Services
{
    public class RolService : IRolService
    {
        public readonly IRolDAO _rolDAO;

        public RolService(IRolDAO rolDAO)
        {
            _rolDAO = rolDAO;
        }

        public async Task<List<RolesDto>> ObtenerRoles()
        {
            try
            {
                return await _rolDAO.ObtenerRolesAsync();
            }
            catch (Exception)
            {
                return new List<RolesDto>();
            }
        }
    }
}
