using SistemaComercialContableAPP.Models.Dto.Perfil;
using SistemaComercialContableAPP.Models.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using static SistemaComercialContableAPP.Models.Repository.AuthRepository;

namespace SistemaComercialContableAPP.Models.Repository
{
    public class PerfilRepository : IPerfilRepository
    {
        private readonly HttpClient _http;

        public PerfilRepository(HttpClient http)
        {
            _http = http;
        }

        public async Task<PerfilDto?> ObtenerPerfilAsync()
        {
            try
            {
                return await _http.GetFromJsonAsync<PerfilDto>("Perfil");
            }
            catch { return null; }
        }

        public async Task<(bool Success, string Message)> ActualizarPerfilAsync(PerfilUpdateDto dto)
        {
            try
            {
                var response = await _http.PutAsJsonAsync("Perfil", dto);
                var result = await response.Content.ReadFromJsonAsync<ErrorResponse>(); 

                if (response.IsSuccessStatusCode)
                    return (true, result?.Message ?? "Perfil actualizado.");

                return (false, result?.Message ?? "Error al actualizar.");
            }
            catch (Exception ex)
            {
                return (false, $"Error de conexión: {ex.Message}");
            }
        }
    }
}
