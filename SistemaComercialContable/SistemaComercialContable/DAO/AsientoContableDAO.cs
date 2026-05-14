using Microsoft.Data.SqlClient;
using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.Data;
using SistemaComercialContable.DTO.AsientosContbales;
using System.Data;

namespace SistemaComercialContable.DAO
{
    public class AsientoContableDAO : IAsientoContableDAO
    {
        private readonly ConexionDB _conexion;

        public AsientoContableDAO(
            ConexionDB conexion)
        {
            _conexion = conexion;
        }

        public async Task<List<AsientoContableDto>>
        ObtenerAsientosAsync(
            int empresaId,
            DateTime? desde,
            DateTime? hasta)
        {
            var lista =
                new List<AsientoContableDto>();

            using var cn =
                _conexion.GetSqlConnection();

            await cn.OpenAsync();

            string query = @"
        SELECT *
        FROM vw_AsientosContablesDetalle
        WHERE EmpresaID = @EmpresaID
          AND (@Desde IS NULL OR FechaAsiento >= @Desde)
          AND (@Hasta IS NULL OR FechaAsiento <= @Hasta)
        ORDER BY FechaAsiento DESC, AsientoID DESC";

            using var cmd =
                new SqlCommand(query, cn);

            cmd.Parameters.AddWithValue(
                "@EmpresaID",
                empresaId);

            cmd.Parameters.AddWithValue(
                "@Desde",
                (object?)desde ?? DBNull.Value);

            cmd.Parameters.AddWithValue(
                "@Hasta",
                (object?)hasta ?? DBNull.Value);

            using var dr =
                await cmd.ExecuteReaderAsync();

            AsientoContableDto? actual = null;

            while (await dr.ReadAsync())
            {
                int asientoId =
                    Convert.ToInt32(
                        dr["AsientoID"]);

                if (
                    actual == null ||
                    actual.AsientoID != asientoId
                )
                {
                    actual =
                        new AsientoContableDto
                        {
                            AsientoID =
                                asientoId,

                            EmpresaID =
                                Convert.ToInt32(
                                    dr["EmpresaID"]),

                            FechaAsiento =
                                Convert.ToDateTime(
                                    dr["FechaAsiento"]),

                            Descripcion =
                                dr["Descripcion"]
                                ?.ToString(),

                            Estado =
                                dr["Estado"]
                                .ToString()!,

                            TotalDebe =
                                Convert.ToDecimal(
                                    dr["TotalDebe"]),

                            TotalHaber =
                                Convert.ToDecimal(
                                    dr["TotalHaber"]),

                            Detalles = []
                        };

                    lista.Add(actual);
                }

                actual.Detalles.Add(
                    new DetalleAsientoDto
                    {
                        DetalleID =
                            Convert.ToInt32(
                                dr["DetalleID"]),

                        CuentaID =
                            Convert.ToInt32(
                                dr["CuentaID"]),

                        CodigoCuenta =
                            dr["CodigoCuenta"]
                            .ToString()!,

                        NombreCuenta =
                            dr["NombreCuenta"]
                            .ToString()!,

                        Debe =
                            Convert.ToDecimal(
                                dr["Debe"]),

                        Haber =
                            Convert.ToDecimal(
                                dr["Haber"])
                    });
            }

            return lista;
        }

        public async Task<AsientoContableDto?>
        ObtenerPorIdAsync(
            int asientoId)
        {
            var lista =
                await ObtenerAsientosAsync(
                    0,
                    null,
                    null);

            return lista.FirstOrDefault(
                x => x.AsientoID == asientoId);
        }

        public async Task<int> CrearAsync(AsientoContableCreateDto dto)
        {
            try
            {
                using var cn = _conexion.GetSqlConnection();
                await cn.OpenAsync();

                using var cmd = new SqlCommand("sp_CrearAsientoContable", cn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // 1. Parámetros simples
                cmd.Parameters.AddWithValue("@EmpresaID", dto.EmpresaID);
                cmd.Parameters.AddWithValue("@FechaAsiento", dto.FechaAsiento);
                cmd.Parameters.AddWithValue("@Descripcion", (object?)dto.Descripcion ?? DBNull.Value);

                // 2. Configuración del Table-Valued Parameter (TVP)
                // IMPORTANTE: El orden de las columnas debe ser EXACTAMENTE igual al TYPE en SQL
                var tablaDetalles = new DataTable();
                tablaDetalles.Columns.Add("CuentaID", typeof(int));
                tablaDetalles.Columns.Add("Debe", typeof(decimal));
                tablaDetalles.Columns.Add("Haber", typeof(decimal));

                foreach (var d in dto.Detalles)
                {
                    tablaDetalles.Rows.Add(d.CuentaID, d.Debe, d.Haber);
                }

                var paramDetalles = cmd.Parameters.AddWithValue("@Detalles", tablaDetalles);
                paramDetalles.SqlDbType = SqlDbType.Structured;
                paramDetalles.TypeName = "dbo.TipoDetalleAsiento"; // Asegúrate que el esquema sea correcto (dbo)

                // 3. Ejecución
                // ExecuteScalarAsync obtendrá el SELECT @AsientoID que pusiste al final de tu SP
                var result = await cmd.ExecuteScalarAsync();

                if (result == null || result == DBNull.Value)
                    throw new Exception("El Stored Procedure no devolvió el ID del asiento creado.");

                return Convert.ToInt32(result);
            }
            catch (SqlException ex)
            {
                // Aquí capturamos los RAISERROR del SP (como "El asiento no está balanceado")
                throw new Exception($"Error en Base de Datos: {ex.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en el DAO: {ex.Message}");
            }
        }
    }
}
