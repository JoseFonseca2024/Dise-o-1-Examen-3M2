using Microsoft.Data.SqlClient;
using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.Data;
using SistemaComercialContable.DTO.Libros_Contables;

namespace SistemaComercialContable.DAO
{
    public class LibrosContablesDAO : ILibrosContablesDAO
    {
        private readonly ConexionDB _conexion;

        public LibrosContablesDAO(ConexionDB conexion)
        {
            _conexion = conexion;
        }

        public async Task<List<LibroDiarioDto>> ObtenerLibroDiario(DateTime? desde, DateTime? hasta)
        {
            var lista = new List<LibroDiarioDto>();

            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            var query = @"
            SELECT *
            FROM VW_LIBRO_DIARIO
            WHERE (@desde IS NULL OR Fecha >= @desde)
              AND (@hasta IS NULL OR Fecha <= @hasta)
            ORDER BY Fecha, AsientoID";

            using var cmd = new SqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@desde", (object?)desde ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@hasta", (object?)hasta ?? DBNull.Value);

            using var dr = await cmd.ExecuteReaderAsync();

            LibroDiarioDto? actual = null;

            while (await dr.ReadAsync())
            {
                int id = Convert.ToInt32(dr["AsientoID"]);

                if (actual == null || actual.AsientoID != id)
                {
                    actual = new LibroDiarioDto
                    {
                        AsientoID = id,
                        Fecha = Convert.ToDateTime(dr["Fecha"]),
                        Descripcion = dr["Descripcion"].ToString()!,
                        Detalles = []
                    };

                    lista.Add(actual);
                }

                actual.Detalles.Add(new LibroDiarioDetalleDto
                {
                    NombreCuenta = dr["NombreCuenta"].ToString()!,
                    Debe = Convert.ToDecimal(dr["Debe"]),
                    Haber = Convert.ToDecimal(dr["Haber"])
                });
            }

            return lista;
        }

        public async Task<List<LibroMayorDto>> ObtenerLibroMayor(DateTime? desde, DateTime? hasta)
        {
            var lista = new List<LibroMayorDto>();

            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            var query = @"
            SELECT *
            FROM VW_LIBRO_MAYOR
            WHERE (@desde IS NULL OR Fecha >= @desde)
              AND (@hasta IS NULL OR Fecha <= @hasta)
            ORDER BY CuentaID, Fecha";

            using var cmd = new SqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@desde", (object?)desde ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@hasta", (object?)hasta ?? DBNull.Value);

            using var dr = await cmd.ExecuteReaderAsync();

            LibroMayorDto? actual = null;

            while (await dr.ReadAsync())
            {
                int cuentaId = Convert.ToInt32(dr["CuentaID"]);

                if (actual == null || actual.CuentaID != cuentaId)
                {
                    actual = new LibroMayorDto
                    {
                        CuentaID = cuentaId,
                        NombreCuenta = dr["NombreCuenta"].ToString()!,
                        Movimientos = []
                    };

                    lista.Add(actual);
                }

                actual.Movimientos.Add(new LibroMayorMovimientoDto
                {
                    Fecha = Convert.ToDateTime(dr["Fecha"]),
                    Descripcion = dr["Descripcion"].ToString()!,
                    Debe = Convert.ToDecimal(dr["Debe"]),
                    Haber = Convert.ToDecimal(dr["Haber"]),
                    Saldo = Convert.ToDecimal(dr["Movimiento"])
                });
            }

            return lista;
        }
    }
}
