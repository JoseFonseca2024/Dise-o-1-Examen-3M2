using Microsoft.Data.SqlClient;
using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.Data;
using SistemaComercialContable.DTO.CatalogoCuentas;
using System.Data;

namespace SistemaComercialContable.DAO
{
    public class CatalogoCuentasDAO : ICatalogoCuentasDAO
    {
        private readonly ConexionDB _conexion;
        public CatalogoCuentasDAO(ConexionDB conexion) => _conexion = conexion;

        public async Task<List<CatalogoCuentasDto>> ListarPorEmpresaAsync(int empresaId)
        {
            var lista = new List<CatalogoCuentasDto>();
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            string query = "SELECT * FROM vw_CatalogoCuentasActivas WHERE EmpresaID = @empId ORDER BY CodigoCuenta";

            using var cmd = new SqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@empId", empresaId);

            using var dr = await cmd.ExecuteReaderAsync();
            while (await dr.ReadAsync())
            {
                lista.Add(new CatalogoCuentasDto
                {
                    CuentaID = (int)dr["CuentaID"],
                    EmpresaID = (int)dr["EmpresaID"],
                    CodigoCuenta = dr["CodigoCuenta"].ToString()!,
                    NombreCuenta = dr["NombreCuenta"].ToString()!,
                    TipoCuentaID = (int)dr["TipoCuentaID"],
                    CuentaPadreID = dr["CuentaPadreID"] == DBNull.Value ? null : (int)dr["CuentaPadreID"],
                    NivelCuenta = (int)dr["NivelCuenta"],
                    PermiteMovimiento = (bool)dr["PermiteMovimiento"],
                    Estado = (bool)dr["Estado"]
                });
            }
            return lista;
        }

        public async Task<int> InsertarCuentaAsync(CatalogoCuentaCreateDto dto)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            using var cmd = new SqlCommand("sp_InsertarCatalogoCuenta", cn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@empId", dto.EmpresaID);
            cmd.Parameters.AddWithValue("@nom", dto.NombreCuenta);
            cmd.Parameters.AddWithValue("@tipo", dto.TipoCuentaID);
            cmd.Parameters.AddWithValue("@padre", (object?)dto.CuentaPadreID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@mov", dto.PermiteMovimiento);

            var result = await cmd.ExecuteScalarAsync();

            if (result == null || result == DBNull.Value)
                throw new Exception("El SP no devolvió el ID del asiento.");

            return Convert.ToInt32(result);
        }

        public async Task<bool> ActualizarNombreCuentaAsync(CatalogoCuentaUpdateDto dto)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            using var cmd = new SqlCommand("sp_ActualizarNombreCuenta", cn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@cuentaId", dto.CuentaID);
            cmd.Parameters.AddWithValue("@nom", dto.NombreCuenta);

            await cmd.ExecuteNonQueryAsync();

            return true;
        }
    }
}
