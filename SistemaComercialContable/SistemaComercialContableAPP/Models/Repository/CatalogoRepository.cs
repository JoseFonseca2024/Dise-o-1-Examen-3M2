using SistemaComercialContableAPP.Models.Dto.CatalogoCuenta;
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
    public class CatalogoRepository : ICatalogoRepository
    {
        private readonly HttpClient _http;
        public CatalogoRepository(HttpClient http) => _http = http;

        public async Task<List<CatalogoCuentasDto>> ObtenerCatalogoAsync(int empresaId)
        {
            try
            {
                var response = await _http.GetAsync($"CatalogoCuentas/empresa/{empresaId}");
                if (response.IsSuccessStatusCode)
                {
                    // Forzamos que ignore las mayúsculas/minúsculas al leer
                    var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    return await response.Content.ReadFromJsonAsync<List<CatalogoCuentasDto>>(opciones) ?? new();
                }
                return new List<CatalogoCuentasDto>();
            }
            catch { return new List<CatalogoCuentasDto>(); }
        }

        public async Task<(bool Success, string Message)> GuardarCuentaAsync(CatalogoCuentaCreateDto dto)
        {
            var response = await _http.PostAsJsonAsync("CatalogoCuentas", dto);
            if (response.IsSuccessStatusCode)
                return (true, "Cuenta guardada.");

            var error = await response.Content.ReadAsStringAsync();
            return (false, error);
        }

        public async Task<(bool Success, string Message)> ActualizarCuentaAsync(CatalogoCuentaUpdateDto dto)
        {
            var response = await _http.PutAsJsonAsync("CatalogoCuentas", dto);

            if (response.IsSuccessStatusCode)
                return (true, "Cuenta actualizada");

            var error = await response.Content.ReadAsStringAsync();

            return (false, error);
        }
    }
}
