using SistemaComercialContableAPP.Controllers;
using SistemaComercialContableAPP.Models.Dto.Login;
using SistemaComercialContableAPP.Models.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Repository
{
    public class AuthRepository : IAuthRepository
    {
        private readonly HttpClient _http;

        public AuthRepository(HttpClient http)
        {
            _http = http;
        }

        public async Task<LoginResponse> LoginAsync(string user, string pass)
        {
            try
            {
                var loginData = new { User = user, Pass = pass };

                var response = await _http.PostAsJsonAsync("Auth/login", loginData);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                    return result ?? new LoginResponse { Ok = false, Message = "Error al deserializar la respuesta." };
                }
                else
                {
                    var errorResult = await response.Content.ReadFromJsonAsync<LoginResponse>();
                    return errorResult ?? new LoginResponse { Ok = false, Message = "Error en la autenticación." };
                }
            }
            catch (Exception ex)
            {
                return new LoginResponse { Ok = false, Message = $"Error de conexión: {ex.Message}" };
            }
        }

        public async Task<(bool Success, string Message)> RegistrarInicialAsync(RegistroInicialDto dto)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("Auth/registrar-inicial", dto);

                if (response.IsSuccessStatusCode)
                {
                    return (true, "Empresa y usuario registrados con éxito.");
                }
                else
                {
                    string errorRaw = await response.Content.ReadAsStringAsync();

                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var errorData = JsonSerializer.Deserialize<ErrorResponse>(errorRaw, options);

                    return (false, errorData?.Message ?? "Error desconocido en el servidor");
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error de comunicación: {ex.Message}");
            }
        }

        public class ErrorResponse
        {
            public string Message { get; set; } = string.Empty;
        }
    }
}
