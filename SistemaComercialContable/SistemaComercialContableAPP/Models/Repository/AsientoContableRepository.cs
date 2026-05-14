using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Repository
{
    public class AsientoContableRepository : IAsientoContableRepository
    {
        private readonly HttpClient _http;

        public AsientoContableRepository(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<AsientoContableDto>> ObtenerAsientosAsync(
            int empresaId,
            DateTime? desde = null,
            DateTime? hasta = null)
        {
            try
            {
                string url = $"AsientosContables?empresaId={empresaId}";

                if (desde.HasValue)
                    url += $"&desde={desde:yyyy-MM-dd}";

                if (hasta.HasValue)
                    url += $"&hasta={hasta:yyyy-MM-dd}";

                return await _http.GetFromJsonAsync<List<AsientoContableDto>>(url) ?? [];
            }
            catch
            {
                return [];
            }
        }

        public async Task<(bool Success, string Message, AsientoContableDto? Data)> CrearAsync(
            AsientoContableCreateDto dto)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("AsientosContables", dto);

                var raw = await response.Content.ReadAsStringAsync();

                // 🔥 SI TODO SALE BIEN
                if (response.IsSuccessStatusCode)
                {
                    var ok = TryDeserialize<ApiResponse<AsientoContableDto>>(raw);

                    return (
                        true,
                        ok?.Message ?? "Asiento registrado correctamente.",
                        ok?.Data
                    );
                }

                // 🔥 SI FALLA (400, 500, etc)
                var errorApi = TryDeserialize<ApiResponse<object>>(raw);

                string message =
                    errorApi?.Message
                    ?? ExtractValidationMessage(raw)
                    ?? raw;

                return (
                    false,
                    $"HTTP {(int)response.StatusCode}: {message}",
                    null
                );
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        private T? TryDeserialize<T>(string json)
        {
            try
            {
                return JsonSerializer.Deserialize<T>(json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
            }
            catch
            {
                return default;
            }
        }

        private string? ExtractValidationMessage(string json)
        {
            try
            {
                using var doc = JsonDocument.Parse(json);

                if (doc.RootElement.TryGetProperty("errors", out var errors))
                {
                    return errors.ToString();
                }

                if (doc.RootElement.TryGetProperty("title", out var title))
                {
                    return title.GetString();
                }
            }
            catch { }

            return null;
        }
    }
}
