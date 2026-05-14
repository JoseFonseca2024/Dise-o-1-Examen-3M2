using Microsoft.Data.SqlClient;
using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.Data;
using SistemaComercialContable.DTO.Perfiles;
using SistemaComercialContable.DTO.Usuario;
using SistemaComercialContable.Models;
using System.Data;

namespace SistemaComercialContable.DAO
{
    public class UsuarioDAO : IUsuarioDAO
    {
        private readonly ConexionDB _conexion;

        public UsuarioDAO(ConexionDB conexion) => _conexion = conexion;

        public async Task<bool> RegistrarUsuarioAsync(RegistroUsuarioDto dto)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            using var cmd = new SqlCommand(Procedimientos.SP_REGISTRARUSUARIO, cn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@EmpresaID", dto.EmpresaID);
            cmd.Parameters.AddWithValue("@RolID", dto.RolID);

            cmd.Parameters.AddWithValue("@NombreUsuario", dto.Usuario.NombreUsuario);
            cmd.Parameters.AddWithValue("@Email", dto.Usuario.Email);
            cmd.Parameters.AddWithValue("@Clave", dto.Usuario.Clave);

            cmd.Parameters.AddWithValue("@PrimerNombre", dto.Perfil.PrimerNombre);
            cmd.Parameters.AddWithValue("@SegundoNombre", (object?)dto.Perfil.SegundoNombre ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@PrimerApellido", dto.Perfil.PrimerApellido);
            cmd.Parameters.AddWithValue("@SegundoApellido", (object?)dto.Perfil.SegundoApellido ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@Cedula", (object?)dto.Perfil.Cedula ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Telefono", (object?)dto.Perfil.Telefono ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Direccion", (object?)dto.Perfil.Direccion ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@SucursalID", (object?)dto.SucursalID ?? DBNull.Value);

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

        public async Task<List<UsuarioDto>> ObtenerUsuariosEmpresa(int empresaId)
        {
            var lista = new List<UsuarioDto>();

            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            string query = @"
                SELECT *
                FROM vw_UsuariosActivos
                WHERE EmpresaID = @empId;
            ";

            using var cmd = new SqlCommand(query, cn);

            cmd.Parameters.AddWithValue("@empId", empresaId);

            using var dr = await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                lista.Add(new UsuarioDto
                {
                    UsuarioID = (int)dr["UsuarioID"],

                    EmpresaID = (int)dr["EmpresaID"],

                    NombreUsuario = dr["NombreUsuario"].ToString()!,

                    Rol = dr["NombreRol"].ToString()!,

                    Email = dr["Email"].ToString()!,

                    Estado = (bool)dr["Estado"]
                });
            }

            return lista;
        }

        public async Task<UsuarioDetalleDto?> ObtenerDetalleUsuario(int usuarioId)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            string query = @"
                            SELECT *
                            FROM vw_UsuarioDetalle
                            WHERE UsuarioID = @usuarioId";

            using var cmd = new SqlCommand(query, cn);

            cmd.Parameters.AddWithValue("@usuarioId", usuarioId);

            using var dr = await cmd.ExecuteReaderAsync();

            if (await dr.ReadAsync())
            {
                return new UsuarioDetalleDto
                {
                    Usuario = new UsuarioDto
                    {
                        UsuarioID = (int)dr["UsuarioID"],
                        EmpresaID = (int)dr["EmpresaID"],
                        NombreUsuario = dr["NombreUsuario"].ToString()!,
                        Email = dr["Email"].ToString()!,
                        RolID = (int)dr["RolID"],
                        Rol = dr["NombreRol"].ToString()!,
                        Estado = (bool)dr["Estado"]
                    },

                    Perfil = new PerfilDto
                    {
                        PrimerNombre = dr["PrimerNombre"].ToString()!,
                        SegundoNombre = dr["SegundoNombre"].ToString()!,
                        PrimerApellido = dr["PrimerApellido"].ToString()!,
                        SegundoApellido = dr["SegundoApellido"].ToString()!,
                        Cedula = dr["Cedula"]?.ToString(),
                        Telefono = dr["Telefono"]?.ToString(),
                        Direccion = dr["Direccion"]?.ToString()
                    },

                    SucursalID = dr["SucursalID"] == DBNull.Value
                        ? null
                        : (int?)dr["SucursalID"]
                };
            }

            return null;
        }

        public async Task<bool> ActualizarUsuarioAsync(int usuarioId, UsuarioUpdateDto dto)
        {
            using var cn = _conexion.GetSqlConnection();

            await cn.OpenAsync();

            using var cmd = new SqlCommand(
                Procedimientos.SP_ACTUALIZARUSUARIO,
                cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UsuarioID", usuarioId);

            cmd.Parameters.AddWithValue("@RolID", dto.RolID);

            cmd.Parameters.AddWithValue("@NombreUsuario",
                dto.NombreUsuario);

            cmd.Parameters.AddWithValue("@Email",
                dto.Email);

            cmd.Parameters.AddWithValue("@SucursalID",
                (object?)dto.SucursalID ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@PrimerNombre",
                dto.Perfil.PrimerNombre);

            cmd.Parameters.AddWithValue("@SegundoNombre",
                (object?)dto.Perfil.SegundoNombre ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@PrimerApellido",
                dto.Perfil.PrimerApellido);

            cmd.Parameters.AddWithValue("@SegundoApellido",
                (object?)dto.Perfil.SegundoApellido ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@Cedula",
                (object?)dto.Perfil.Cedula ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@Telefono",
                (object?)dto.Perfil.Telefono ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@Direccion",
                (object?)dto.Perfil.Direccion ?? DBNull.Value);

            await cmd.ExecuteNonQueryAsync();

            return true;
        }

        public async Task<bool> DeshabilitarUsuarioAsync(int usuarioId)
        {
            using var cn = _conexion.GetSqlConnection();

            await cn.OpenAsync();

            string query = @"UPDATE Usuarios SET Estado = 0 WHERE UsuarioID = @id";

            using var cmd = new SqlCommand(query, cn);

            cmd.Parameters.AddWithValue("@id", usuarioId);

            await cmd.ExecuteNonQueryAsync();

            return true;
        }
    }
}
