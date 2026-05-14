using Newtonsoft.Json;
using SistemaComercialContableAPP.Models.Dto.Cliente;
using SistemaComercialContableAPP.Models.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Repository
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly HttpClient _http;

        public ClienteRepository(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<ClienteDto>> GetClientesAsync(int empresaId)
        {
            try
            {
                var response = await _http.GetAsync($"Clientes/empresa/{empresaId}");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<ClienteDto>>(content) ?? new List<ClienteDto>();
                }
                return new List<ClienteDto>();
            }
            catch
            {
                return new List<ClienteDto>();
            }
        }

        public async Task<(bool Success, string Message)> CreateAsync(ClienteCreateDto dto)
        {
            var response = await _http.PostAsJsonAsync("Clientes", dto);
            return await ProcessResponse(response);
        }

        public async Task<(bool Success, string Message)> UpdateAsync(int id, ClienteUpdateDto dto)
        {
            var response = await _http.PutAsJsonAsync($"Clientes/{id}", dto);
            return await ProcessResponse(response);
        }

        public async Task<(bool Success, string Message)> DeleteAsync(int id)
        {
            var response = await _http.DeleteAsync($"Clientes/{id}");
            return await ProcessResponse(response);
        }

        private async Task<(bool Success, string Message)> ProcessResponse(HttpResponseMessage response)
        {
            var content = await response.Content.ReadAsStringAsync();
            try
            {
                var result = JsonConvert.DeserializeAnonymousType(content, new { success = false, message = "" });

                if (response.IsSuccessStatusCode)
                    return (true, result?.message ?? "OK");

                return (false, result?.message ?? "Error en el servidor");
            }
            catch
            {
                return (false, $"Error: {response.StatusCode}");
            }
        }
    }
}
