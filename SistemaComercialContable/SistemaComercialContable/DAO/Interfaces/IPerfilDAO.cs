using SistemaComercialContable.DTO.Perfiles;

namespace SistemaComercialContable.DAO.Interfaces
{
    public interface IPerfilDAO
    {
        Task<PerfilDto?> ObtenerPerfilAsync(int usuarioId);
        Task<bool> ActualizarPerfilAsync(int usuarioId, PerfilUpdateDto dto);
    }
}
