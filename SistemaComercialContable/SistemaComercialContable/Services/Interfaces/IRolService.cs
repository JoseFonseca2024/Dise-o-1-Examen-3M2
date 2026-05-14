using SistemaComercialContable.DTO;

namespace SistemaComercialContable.Services.Interfaces
{
    public interface IRolService
    {
        Task<List<RolesDto>> ObtenerRoles();
    }
}
