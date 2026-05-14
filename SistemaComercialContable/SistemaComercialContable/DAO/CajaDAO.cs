using Microsoft.Data.SqlClient;
using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.Data;
using SistemaComercialContable.DTO.Caja;
using System.Data;

namespace SistemaComercialContable.DAO
{
    public class CajaDAO : ICajaDAO
    {
        private readonly ConexionDB _conexion;

        public CajaDAO(ConexionDB conexion)
        {
            _conexion = conexion;
        }

        public async Task<bool> RegistrarCajaAsync(int empresaId,CajaCreateDto dto)
        {
            using var cn = _conexion.GetSqlConnection();

            await cn.OpenAsync();

            using var cmd = new SqlCommand(
                "sp_InsertarCaja",
                cn);

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@EmpresaID",
                empresaId);

            cmd.Parameters.AddWithValue(
                "@SucursalID",
                dto.SucursalID);

            cmd.Parameters.AddWithValue(
                "@NombreCaja",
                dto.NombreCaja);

            try
            {
                await cmd.ExecuteNonQueryAsync();

                return true;
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<CajaDto>> ObtenerCajasSucursalAsync(int sucursalId)
        {
            var lista = new List<CajaDto>();

            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            string query = @"
        SELECT *
        FROM vw_CajasActivas
        WHERE SucursalID = @SucursalID";

            using var cmd = new SqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@SucursalID", sucursalId);

            using var dr = await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                lista.Add(new CajaDto
                {
                    CajaID = (int)dr["CajaID"],
                    SucursalID = (int)dr["SucursalID"],
                    CuentaID = (int)dr["CuentaID"],
                    NombreCaja = dr["NombreCaja"].ToString()!,
                    SaldoActual = (decimal)dr["SaldoActual"],
                    Estado = (bool)dr["Estado"]
                });
            }

            return lista;
        }

        public async Task<List<CajaDto>> ObtenerCajasEmpresaAsync(int empresaId)
        {
            var lista = new List<CajaDto>();

            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            string query = @"
        SELECT CajaID, SucursalID, CuentaID, NombreCaja, SaldoActual, Estado
        FROM vw_CajasActivasPorEmpresa
        WHERE EmpresaID = @EmpresaID";

            using var cmd = new SqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@EmpresaID", empresaId);

            using var dr = await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                lista.Add(new CajaDto
                {
                    CajaID = (int)dr["CajaID"],
                    SucursalID = (int)dr["SucursalID"],
                    CuentaID = (int)dr["CuentaID"],
                    NombreCaja = dr["NombreCaja"].ToString()!,
                    SaldoActual = (decimal)dr["SaldoActual"],
                    Estado = (bool)dr["Estado"]
                });
            }

            return lista;
        }

        public async Task<bool> ActualizarCajaAsync(
    int cajaId,
    CajaUpdateDto dto)
        {
            using var cn =
                _conexion.GetSqlConnection();

            await cn.OpenAsync();

            using var cmd = new SqlCommand(
                "sp_ActualizarCaja",
                cn);

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@CajaID",
                cajaId);

            cmd.Parameters.AddWithValue(
                "@NombreCaja",
                dto.NombreCaja);

            await cmd.ExecuteNonQueryAsync();

            return true;
        }

        public async Task<bool> DeshabilitarCajaAsync(int cajaId)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            using var cmd = new SqlCommand("sp_DeshabilitarCajaCompleto", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@CajaID", cajaId);

            try
            {
                await cmd.ExecuteNonQueryAsync();
                return true;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al deshabilitar caja y cuenta: " + ex.Message);
            }
        }
    }
}

