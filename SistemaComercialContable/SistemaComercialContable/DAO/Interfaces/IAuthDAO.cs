using SistemaComercialContable.DTO.Login;

namespace SistemaComercialContable.DAO.Interfaces
{
    public interface IAuthDAO
    {
        Task<bool> RegistrarInicialAsync(RegistroInicialDto dto);
        Task<LoginUsuarioDto?> LoginAsync(LoginRequestDto login);
    }
}