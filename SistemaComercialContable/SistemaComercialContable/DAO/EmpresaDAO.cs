using Microsoft.Data.SqlClient;
using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.Data;
using SistemaComercialContable.DTO;
using System.Data;

namespace SistemaComercialContable.DAO
{
    public class EmpresaDAO : IEmpresaDAO
    {
        private readonly ConexionDB _conexion;
        public EmpresaDAO(ConexionDB conexion) => _conexion = conexion;

        public async Task<EmpresaDto?> ObtenerPorIdAsync(int empresaId)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();
            string query = "SELECT * FROM vw_Datos_Empresa WHERE EmpresaID = @id";
            using var cmd = new SqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@id", empresaId);

            using var dr = await cmd.ExecuteReaderAsync();
            if (await dr.ReadAsync())
            {
                return new EmpresaDto
                {
                    EmpresaID = (int)dr["EmpresaID"],
                    NombreEmpresa = dr["NombreEmpresa"].ToString()!,
                    RUC = dr["RUC"].ToString()!,
                    Direccion = dr["Direccion"]?.ToString(),
                    Telefono = dr["Telefono"]?.ToString(),
                    FechaCreacion = (DateTime)dr["FechaCreacion"]
                };
            }
            return null;
        }

        public async Task<bool> ActualizarAsync(int empresaId, EmpresaUpdateDto dto)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();
            using var cmd = new SqlCommand(Procedimientos.SP_ACTUALIZAREMPRESA, cn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@EmpresaId", empresaId);
            cmd.Parameters.AddWithValue("@Nombre", dto.NombreEmpresa);
            cmd.Parameters.AddWithValue("@RUC", dto.RUC);
            cmd.Parameters.AddWithValue("@Dir", (object?)dto.Direccion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Tel", (object?)dto.Telefono ?? DBNull.Value);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}
