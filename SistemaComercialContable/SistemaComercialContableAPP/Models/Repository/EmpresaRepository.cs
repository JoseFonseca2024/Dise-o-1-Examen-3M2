using SistemaComercialContableAPP.Models.Dto.Empresa;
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
    public class EmpresaRepository : IEmpresaRepository
    {
        private readonly HttpClient _http;

        public EmpresaRepository(HttpClient http)
        {
            _http = http;
        }

        public async Task<EmpresaDto?> ObtenerDatosEmpresaAsync()
        {
            try
            {
                // GET api/Empresa
                return await _http.GetFromJsonAsync<EmpresaDto>("Empresa");
            }
            catch { return null; }
        }

        public async Task<(bool Success, string Message)> ActualizarEmpresaAsync(EmpresaUpdateDto dto)
        {
            try
            {
                var response = await _http.PutAsJsonAsync("Empresa", dto);
                var result = await response.Content.ReadFromJsonAsync<ErrorResponse>();

                if (response.IsSuccessStatusCode)
                    return (true, result?.Message ?? "Datos de empresa actualizados.");

                return (false, result?.Message ?? "Error al actualizar la empresa.");
            }
            catch (Exception ex)
            {
                return (false, $"Error de red: {ex.Message}");
            }
        }
    }
}
