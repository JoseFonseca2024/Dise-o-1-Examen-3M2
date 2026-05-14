using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.DTO.AsientosContbales;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Services
{
    public class AsientoContableService
        : IAsientoContableService
    {
        private readonly IAsientoContableDAO _dao;

        public AsientoContableService(
            IAsientoContableDAO dao)
        {
            _dao = dao;
        }

        public async Task<List<AsientoContableDto>>
        ObtenerAsientosAsync(
            int empresaId,
            DateTime? desde,
            DateTime? hasta)
        {
            return await _dao
                .ObtenerAsientosAsync(
                    empresaId,
                    desde,
                    hasta);
        }

        public async Task<(bool Success, string Message, AsientoContableDto? Data)> CrearAsync(AsientoContableCreateDto dto)
        {
            try
            {
                // --- VALIDACIONES DE NEGOCIO (CAPA DE APLICACIÓN) ---
                if (dto.Detalles == null || dto.Detalles.Count < 2)
                    return (false, "Un asiento contable requiere al menos dos movimientos (partida doble).", null);

                if (dto.Detalles.Any(x => x.Debe > 0 && x.Haber > 0))
                    return (false, "Error en línea de detalle: No se permite registrar valores en Debe y Haber simultáneamente.", null);

                if (dto.Detalles.Any(x => x.Debe == 0 && x.Haber == 0))
                    return (false, "Existen líneas de detalle con montos en cero.", null);

                // Validación de balance con redondeo a 2 decimales para evitar errores de precisión
                decimal totalDebe = Math.Round(dto.Detalles.Sum(x => x.Debe), 2);
                decimal totalHaber = Math.Round(dto.Detalles.Sum(x => x.Haber), 2);

                if (totalDebe != totalHaber)
                    return (false, $"El asiento no está balanceado. Debe: {totalDebe} | Haber: {totalHaber}", null);

                // --- LLAMADA AL DAO ---
                // El DAO lanzará una excepción si el SP devuelve un RAISERROR
                int id = await _dao.CrearAsync(dto);

                // Recuperamos el objeto completo para devolverlo al cliente
                var asiento = await _dao.ObtenerPorIdAsync(id);

                return (true, "Asiento registrado con éxito.", asiento);
            }
            catch (Exception ex)
            {
                // Aquí capturamos errores de base de datos o de conexión
                return (false, ex.Message, null);
            }
        }
    }
}

