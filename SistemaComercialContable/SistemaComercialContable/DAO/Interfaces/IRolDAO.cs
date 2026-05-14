using SistemaComercialContable.DTO;

namespace SistemaComercialContable.DAO.Interfaces
{
    public interface IRolDAO
    {
        Task<List<RolesDto>> ObtenerRolesAsync();
    }
}
