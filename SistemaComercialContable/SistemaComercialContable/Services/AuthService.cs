using SistemaComercialContable.DAO;
using SistemaComercialContable.DTO.Login;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Services
{
    public class AuthService : IAuthService
    {
        private readonly AuthDAO _authDao;
        private readonly JwtService _jwtService;

        public AuthService(AuthDAO authDao, JwtService jwtService)
        {
            _authDao = authDao;
            _jwtService = jwtService;
        }

        public async Task<(bool Success, string Message)> RegistrarEmpresaInicialAsync(RegistroInicialDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Usuario.Clave) || dto.Usuario.Clave.Length < 8)
                {
                    return (false, "La contraseña debe tener al menos 8 caracteres.");
                }

                if (string.IsNullOrWhiteSpace(dto.Perfil.Cedula))
                {
                    return (false, "La cedula es obligatoria para el registro.");
                }

                if (dto.Perfil.Cedula.Length != 16) //considerando guiones
                {
                    return (false, "La cédula debe tener 14 caracteres");
                }

                if (string.IsNullOrWhiteSpace(dto.Empresa.RUC))
                {
                    return (false, "El RUC es obligatorio para el registro.");
                }

                if (dto.Empresa.RUC.Length != 14)
                {
                    return (false, "El RUC debe tener 14 caracteres");
                }

                bool resultado = await _authDao.RegistrarInicialAsync(dto);

                if (resultado)
                {
                    return (true, "Empresa y usuario administrador registrados exitosamente.");
                }

                return (false, "No se pudo completar el registro.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Message, string Token, LoginUsuarioDto? User)> LoginAsync(LoginRequestDto login)
        {
            try
            {
                var usuario = await _authDao.LoginAsync(login);

                if (usuario == null)
                    return (false, "Credenciales incorrectas", string.Empty, null);

                // Generamos el token usando nuestro servicio
                string token = _jwtService.GenerateToken(usuario);

                return (true, "Login exitoso", token, usuario);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, string.Empty, null);
            }
        }
    }
}
