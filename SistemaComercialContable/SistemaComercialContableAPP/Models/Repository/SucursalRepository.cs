using SistemaComercialContableAPP.Models.Dto.Sucursal;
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
    public class SucursalRepository : ISucursalRepository
    {
        private readonly HttpClient _http;

        public SucursalRepository(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<SucursalDto>> ListarSucursalesAsync(int empresaId)
        {
            try
            {
                var sucursales = await _http.GetFromJsonAsync<List<SucursalDto>>($"Sucursal/empresa/{empresaId}");
                return sucursales ?? new List<SucursalDto>();
            }
            catch { return new List<SucursalDto>(); }
        }

        public async Task<(bool Success, string Message)> InsertarAsync(SucursalCreateDto dto)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("Sucursal", dto);
                var result = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                return (response.IsSuccessStatusCode, result?.Message ?? "Operación finalizada.");
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        public async Task<(bool Success, string Message)> ActualizarAsync(int id, SucursalUpdateDto dto)
        {
            try
            {
                var response = await _http.PutAsJsonAsync($"Sucursal/{id}", dto);
                var result = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                return (response.IsSuccessStatusCode, result?.Message ?? "Operación finalizada.");
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        public async Task<(bool Success, string Message)> EliminarAsync(int id)
        {
            try
            {
                var response = await _http.DeleteAsync($"Sucursal/{id}");
                var result = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                return (response.IsSuccessStatusCode, result?.Message ?? "Sucursal eliminada.");
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        public async Task<SucursalDto?>ObtenerSucursalUsuarioAsync(int usuarioId)
        {
            try
            {
                return await _http.GetFromJsonAsync<SucursalDto>(
                    $"Sucursal/usuario/{usuarioId}");
            }
            catch
            {
                return null;
            }
        }
    }
}
