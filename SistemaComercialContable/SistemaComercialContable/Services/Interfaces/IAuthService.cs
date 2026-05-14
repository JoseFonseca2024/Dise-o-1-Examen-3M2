using SistemaComercialContable.DTO.Login;

namespace SistemaComercialContable.Services.Interfaces
{
    public interface IAuthService
    {
        Task<(bool Success, string Message)> RegistrarEmpresaInicialAsync(RegistroInicialDto dto);
        Task<(bool Success, string Message, string Token, LoginUsuarioDto? User)> LoginAsync(LoginRequestDto login);
    }
}
