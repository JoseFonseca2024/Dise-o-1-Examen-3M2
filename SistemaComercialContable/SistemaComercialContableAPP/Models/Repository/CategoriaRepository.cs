using SistemaComercialContableAPP.Models.Dto;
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
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly HttpClient _http;

        public CategoriaRepository(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<CategoriaDto>> ListarCategoriasAsync(int empresaId)
        {
            try
            {
                return await _http.GetFromJsonAsync<List<CategoriaDto>>($"Categorias/empresa/{empresaId}")
                       ?? new List<CategoriaDto>();
            }
            catch { return new List<CategoriaDto>(); }
        }

        public async Task<(bool Success, string Message)> RegistrarCategoriaAsync(CategoriaCreateDto dto)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("Categorias", dto);
                var result = await response.Content.ReadFromJsonAsync<ErrorResponse>();

                if (response.IsSuccessStatusCode)
                    return (true, result?.Message ?? "Categoría registrada.");

                return (false, result?.Message ?? "Error al registrar la categoría.");
            }
            catch (Exception ex) { return (false, $"Error de red: {ex.Message}"); }
        }

        public async Task<(bool Success, string Message)> ActualizarCategoriaAsync(int id, CategoriaUpdateDto dto)
        {
            try
            {
                var response = await _http.PutAsJsonAsync($"Categorias/{id}", dto);
                var result = await response.Content.ReadFromJsonAsync<ErrorResponse>();

                if (response.IsSuccessStatusCode)
                    return (true, result?.Message ?? "Categoría actualizada.");

                return (false, result?.Message ?? "Error al actualizar la categoría.");
            }
            catch (Exception ex) { return (false, $"Error de red: {ex.Message}"); }
        }

        public async Task<(bool Success, string Message)> EliminarCategoriaAsync(int id)
        {
            try
            {
                var response = await _http.DeleteAsync($"Categorias/{id}");
                var result = await response.Content.ReadFromJsonAsync<ErrorResponse>();

                if (response.IsSuccessStatusCode)
                    return (true, result?.Message ?? "Categoría eliminada.");

                return (false, result?.Message ?? "No se puede eliminar la categoría.");
            }
            catch (Exception ex) { return (false, $"Error de red: {ex.Message}"); }
        }
    }
}
