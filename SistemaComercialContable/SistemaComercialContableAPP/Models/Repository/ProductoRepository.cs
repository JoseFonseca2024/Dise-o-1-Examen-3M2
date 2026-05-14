using SistemaComercialContableAPP.Models.Dto.Producto;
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
    public class ProductoRepository : IProductoRepository
    {
        private readonly HttpClient _http;

        public ProductoRepository(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<ProductoDto>> ListarProductosPorEmpresaAsync(int empresaId)
        {
            try
            {
                // GET api/Productos/empresa/1
                return await _http.GetFromJsonAsync<List<ProductoDto>>($"Productos/empresa/{empresaId}")
                       ?? new List<ProductoDto>();
            }
            catch { return new List<ProductoDto>(); }
        }

        public async Task<(bool Success, string Message)> RegistrarProductoAsync(ProductoCreateDto dto)
        {
            try
            {
                // POST api/Productos
                // Recordar que el DTO ya lleva CuentaPadreID para la automatización en el SP
                var response = await _http.PostAsJsonAsync("Productos", dto);
                var result = await response.Content.ReadFromJsonAsync<ErrorResponse>();

                if (response.IsSuccessStatusCode)
                    return (true, result?.Message ?? "Producto registrado exitosamente.");

                return (false, result?.Message ?? "Error al registrar el producto.");
            }
            catch (Exception ex) { return (false, $"Error de red: {ex.Message}"); }
        }

        public async Task<(bool Success, string Message)> ActualizarProductoAsync(int id, ProductoUpdateDto dto)
        {
            try
            {
                // PUT api/Productos/5
                var response = await _http.PutAsJsonAsync($"Productos/{id}", dto);
                var result = await response.Content.ReadFromJsonAsync<ErrorResponse>();

                if (response.IsSuccessStatusCode)
                    return (true, result?.Message ?? "Producto actualizado correctamente.");

                return (false, result?.Message ?? "Error al actualizar el producto.");
            }
            catch (Exception ex) { return (false, $"Error de red: {ex.Message}"); }
        }

        public async Task<(bool Success, string Message)> EliminarProductoAsync(int id)
        {
            try
            {
                // DELETE api/Productos/5 (Baja lógica en el servidor)
                var response = await _http.DeleteAsync($"Productos/{id}");
                var result = await response.Content.ReadFromJsonAsync<ErrorResponse>();

                if (response.IsSuccessStatusCode)
                    return (true, result?.Message ?? "Producto dado de baja.");

                return (false, result?.Message ?? "No se pudo dar de baja el producto.");
            }
            catch (Exception ex) { return (false, $"Error de red: {ex.Message}"); }
        }

        public async Task<List<InventarioSucursalDto>>
       ObtenerInventarioSucursalAsync(
           int sucursalId)
        {
            try
            {
                return await _http
                    .GetFromJsonAsync<List<InventarioSucursalDto>>(
                        $"Productos/inventario/sucursal/{sucursalId}")
                       ?? new List<InventarioSucursalDto>();
            }
            catch
            {
                return new List<InventarioSucursalDto>();
            }
        }

        public async Task<(bool Success, string Message)>
            InicializarStockProductoAsync(
                InicializarStockDto dto)
        {
            try
            {
                var response =
                    await _http.PostAsJsonAsync(
                        "Productos/inventario/inicializar",
                        dto);

                var result =
                    await response.Content
                        .ReadFromJsonAsync<ErrorResponse>();

                if (response.IsSuccessStatusCode)
                {
                    return (
                        true,
                        result?.Message
                        ?? "Stock inicializado correctamente."
                    );
                }

                return (
                    false,
                    result?.Message
                    ?? "No se pudo inicializar el stock."
                );
            }
            catch (Exception ex)
            {
                return (
                    false,
                    $"Error de red: {ex.Message}"
                );
            }
        }

        public async Task<(bool Success, string Message)>
            ActualizarStockMinMaxAsync(
                ActualizarStockMinMaxDto dto)
        {
            try
            {
                var response =
                    await _http.PutAsJsonAsync(
                        $"Productos/inventario/config-stock/{dto.SucursalID}/{dto.ProductoID}",
                        dto);

                var result =
                    await response.Content
                        .ReadFromJsonAsync<ErrorResponse>();

                if (response.IsSuccessStatusCode)
                {
                    return
                    (
                        true,
                        result?.Message
                        ?? "Stock mínimo y máximo actualizados."
                    );
                }

                return
                (
                    false,
                    result?.Message
                    ?? "No se pudo actualizar el stock."
                );
            }
            catch (Exception ex)
            {
                return
                (
                    false,
                    $"Error de red: {ex.Message}"
                );
            }
        }
    }
}
