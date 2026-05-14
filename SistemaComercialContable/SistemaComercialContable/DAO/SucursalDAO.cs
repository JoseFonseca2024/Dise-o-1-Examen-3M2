using Microsoft.Data.SqlClient;
using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.Data;
using SistemaComercialContable.DTO;
using System.Data;

namespace SistemaComercialContable.DAO
{
    public class SucursalDAO : ISucursalDAO
    {
        private readonly ConexionDB _conexion;
        public SucursalDAO(ConexionDB conexion) => _conexion = conexion;

        public async Task<List<SucursalDto>> ListarSucursalesAsync(int empresaId)
        {
            var lista = new List<SucursalDto>();
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();
            string query = "SELECT * FROM vw_Sucursales_Activas WHERE EmpresaID = @empId AND Estado = 1";
            using var cmd = new SqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@empId", empresaId);

            using var dr = await cmd.ExecuteReaderAsync();
            while (await dr.ReadAsync())
            {
                lista.Add(new SucursalDto
                {
                    SucursalID = (int)dr["SucursalID"],
                    NombreSucursal = dr["NombreSucursal"].ToString()!,
                    Direccion = dr["Direccion"]?.ToString(),
                    Telefono = dr["Telefono"]?.ToString(),
                    Estado = (bool)dr["Estado"]
                });
            }
            return lista;
        }

        public async Task<bool> InsertarAsync(SucursalCreateDto dto)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();
            using var cmd = new SqlCommand(Procedimientos.SP_INSERTARSUCURSAL, cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@EmpresaId", dto.EmpresaID);
            cmd.Parameters.AddWithValue("@Nombre", dto.NombreSucursal);
            cmd.Parameters.AddWithValue("@Dir", (object?)dto.Direccion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Tel", (object?)dto.Telefono ?? DBNull.Value);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> ActualizarAsync(int sucursalId, int empresaId, SucursalUpdateDto dto)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();
            using var cmd = new SqlCommand(Procedimientos.SP_ACTUALIZARSUCURSAL, cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@SucursalId", sucursalId);
            cmd.Parameters.AddWithValue("@EmpresaId", empresaId);
            cmd.Parameters.AddWithValue("@Nombre", dto.NombreSucursal);
            cmd.Parameters.AddWithValue("@Dir", (object?)dto.Direccion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Tel", (object?)dto.Telefono ?? DBNull.Value);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> EliminarLogicoAsync(int sucursalId, int empresaId)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();
            using var cmd = new SqlCommand(Procedimientos.SP_CAMBIARESTADOSUCURSAL, cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@SucursalId", sucursalId);
            cmd.Parameters.AddWithValue("@EmpresaId", empresaId);
            cmd.Parameters.AddWithValue("@NuevoEstado", 0); // Desactivar
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<SucursalDto?> ObtenerSucursalUsuarioAsync(int usuarioId)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            string query = @"
        SELECT TOP 1 SucursalID, NombreSucursal, Direccion, Telefono, Estado
        FROM vw_SucursalesUsuarioActivas
        WHERE UsuarioID = @UsuarioID";

            using var cmd = new SqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@UsuarioID", usuarioId);

            using var dr = await cmd.ExecuteReaderAsync();

            if (await dr.ReadAsync())
            {
                return new SucursalDto
                {
                    SucursalID = (int)dr["SucursalID"],
                    NombreSucursal = dr["NombreSucursal"].ToString()!,
                    Direccion = dr["Direccion"].ToString()!,
                    Telefono = dr["Telefono"].ToString()!,
                    Estado = (bool)dr["Estado"]
                };
            }

            return null;
        }
    }
}
