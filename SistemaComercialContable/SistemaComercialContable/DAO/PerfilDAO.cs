using Microsoft.Data.SqlClient;
using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.Data;
using SistemaComercialContable.DTO.Perfiles;
using System.Data;

namespace SistemaComercialContable.DAO
{
    public class PerfilDAO : IPerfilDAO
    {
        private readonly ConexionDB _conexion;

        public PerfilDAO(ConexionDB conexion)
        {
            _conexion = conexion;
        }

        public async Task<PerfilDto?> ObtenerPerfilAsync(int usuarioId)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            string query = @"SELECT * FROM vw_Perfil_Del_Usuario WHERE UsuarioID = @UsuarioId";

            using var cmd = new SqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);

            using var dr = await cmd.ExecuteReaderAsync();
            if (await dr.ReadAsync())
            {
                return new PerfilDto
                {
                    PerfilID = (int)dr["PerfilID"],
                    UsuarioID = (int)dr["UsuarioID"],
                    PrimerNombre = dr["PrimerNombre"].ToString()!,
                    SegundoNombre = dr["SegundoNombre"]?.ToString() ?? "",
                    PrimerApellido = dr["PrimerApellido"].ToString()!,
                    SegundoApellido = dr["SegundoApellido"]?.ToString() ?? "",
                    Cedula = dr["Cedula"].ToString(),
                    Telefono = dr["Telefono"].ToString(),
                    Direccion = dr["Direccion"].ToString()
                };
            }
            return null;
        
        }

        public async Task<bool> ActualizarPerfilAsync(int usuarioId, PerfilUpdateDto dto)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            using var cmd = new SqlCommand(Procedimientos.SP_ACTUALIZARPERFILUSUARIO, cn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@PN", dto.PrimerNombre);
            cmd.Parameters.AddWithValue("@SN", (object?)dto.SegundoNombre ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PA", dto.PrimerApellido);
            cmd.Parameters.AddWithValue("@SA", (object?)dto.SegundoApellido ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Ced", (object?)dto.Cedula ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Tel", (object?)dto.Telefono ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Dir", (object?)dto.Direccion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}
