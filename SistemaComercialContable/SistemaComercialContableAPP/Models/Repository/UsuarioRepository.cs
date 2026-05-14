using SistemaComercialContableAPP.Models.Dto.Usuario;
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
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly HttpClient _http;

        public UsuarioRepository(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<UsuarioDto>> ObtenerUsuarioEmpresa(int empresaId)
        {
            try
            {
                var usuarios = await _http.GetFromJsonAsync<List<UsuarioDto>>($"Usuario/empresa/{empresaId}");
                return usuarios ?? new List<UsuarioDto>();
            }
            catch { return new List<UsuarioDto>(); }
        }

        public async Task<UsuarioDetalleDto?> ObtenerDetalleUsuario(int usuarioId)
        {
            try
            {
                return await _http.GetFromJsonAsync<UsuarioDetalleDto>(
                    $"Usuario/detalle/{usuarioId}"
                );
            }
            catch
            {
                return null;
            }
        }

        public async Task<(bool Success, string Message)> RegistrarUsuarioAsync(RegistroUsuarioDto dto)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("Usuario", dto);
                var result = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                return (response.IsSuccessStatusCode, result?.Message ?? "Operación finalizada.");
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        public async Task<(bool Success, string Message)> ActualizarUsuarioAsync(int usuarioId, UsuarioUpdateDto dto)
        {
            try
            {
                var response = await _http.PutAsJsonAsync(
                    $"Usuario/{usuarioId}",
                    dto);

                var result = await response.Content
                    .ReadFromJsonAsync<ErrorResponse>();

                return (
                    response.IsSuccessStatusCode,
                    result?.Message ?? "Actualizado."
                );
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Message)> DeshabilitarUsuarioAsync(int usuarioId)
        {
            try
            {
                var response = await _http.DeleteAsync(
                    $"Usuario/{usuarioId}");

                var result = await response.Content
                    .ReadFromJsonAsync<ErrorResponse>();

                return (
                    response.IsSuccessStatusCode,
                    result?.Message ?? "Usuario deshabilitado."
                );
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
