using SistemaComercialContableAPP.Models.Dto.Caja;
using SistemaComercialContableAPP.Models.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Repository
{
    public class CajaRepository : ICajaRepository
    {
        private readonly HttpClient _http;

        public CajaRepository(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<CajaDto>> ObtenerCajasEmpresaAsync(int empresaId)
        {
            try
            {
                var response = await _http.GetAsync(
                    $"Caja/empresa/{empresaId}");

                if (response.IsSuccessStatusCode)
                {
                    var opciones =
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        };

                    return await response.Content
                        .ReadFromJsonAsync<List<CajaDto>>(opciones)
                        ?? new();
                }

                return new List<CajaDto>();
            }
            catch
            {
                return new List<CajaDto>();
            }
        }

        public async Task<List<CajaDto>> ObtenerCajasSucursalAsync(int sucursalId)
        {
            try
            {
                var response = await _http.GetAsync(
                    $"Caja/sucursal/{sucursalId}");

                if (response.IsSuccessStatusCode)
                {
                    var opciones =
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        };

                    return await response.Content
                        .ReadFromJsonAsync<List<CajaDto>>(opciones)
                        ?? new();
                }

                return new List<CajaDto>();
            }
            catch
            {
                return new List<CajaDto>();
            }
        }

        public async Task<(bool Success, string Message)> RegistrarCajaAsync(int empresaId, CajaCreateDto dto)
        {
            try
            {
                var response = await _http.PostAsJsonAsync($"Caja?empresaId={empresaId}", dto);

                var content = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(content))
                    return (response.IsSuccessStatusCode, "El servidor no envió respuesta.");

                if (content.Trim().StartsWith("<"))
                    return (false, "Error del servidor (Ruta no encontrada o error interno).");

                var json = JsonNode.Parse(content);
                string mensajeServidor = json?["message"]?.ToString()
                                        ?? json?["Message"]?.ToString()
                                        ?? "Operación finalizada.";

                return (response.IsSuccessStatusCode, mensajeServidor);
            }
            catch (Exception ex)
            {
                return (false, "Error de conexión: " + ex.Message);
            }
        }

        public async Task<(bool Success, string Message)>
            ActualizarCajaAsync(int cajaId, CajaUpdateDto dto)
        {
            try
            {
                var response = await _http.PutAsJsonAsync(
                    $"Caja/{cajaId}",
                    dto);

                if (response.IsSuccessStatusCode)
                    return (true, "Caja actualizada correctamente.");

                var error =
                    await response.Content.ReadAsStringAsync();

                return (false, error);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Message)>
            DeshabilitarCajaAsync(int cajaId)
        {
            try
            {
                var response = await _http.DeleteAsync(
                    $"Caja/{cajaId}");

                if (response.IsSuccessStatusCode)
                    return (true, "Caja deshabilitada.");

                var error =
                    await response.Content.ReadAsStringAsync();

                return (false, error);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
