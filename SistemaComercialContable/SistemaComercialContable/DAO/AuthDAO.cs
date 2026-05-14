using Microsoft.Data.SqlClient;
using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.Data;
using SistemaComercialContable.DTO.Login;
using System.Data;

namespace SistemaComercialContable.DAO
{
    public class AuthDAO : IAuthDAO
    {
        private readonly ConexionDB _conexion;

        public AuthDAO(ConexionDB conexion)
        {
            _conexion = conexion;
        }

        public async Task<bool> RegistrarInicialAsync(RegistroInicialDto dto)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            using var cmd = new SqlCommand(Procedimientos.SP_REGISTRARINICIAL, cn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@NombreEmpresa", dto.Empresa.NombreEmpresa);
            cmd.Parameters.AddWithValue("@RUC", dto.Empresa.RUC);
            cmd.Parameters.AddWithValue("@DireccionEmpresa", (object?)dto.Empresa.Direccion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TelefonoEmpresa", (object?)dto.Empresa.Telefono ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@NombreUsuario", dto.Usuario.NombreUsuario);
            cmd.Parameters.AddWithValue("@Email", dto.Usuario.Email);
            cmd.Parameters.AddWithValue("@Clave", dto.Usuario.Clave);

            cmd.Parameters.AddWithValue("@PrimerNombre", dto.Perfil.PrimerNombre);
            cmd.Parameters.AddWithValue("@SegundoNombre", (object?)dto.Perfil.SegundoNombre ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PrimerApellido", dto.Perfil.PrimerApellido);
            cmd.Parameters.AddWithValue("@SegundoApellido", (object?)dto.Perfil.SegundoApellido ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Cedula", (object?)dto.Perfil.Cedula ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TelefonoPerfil", (object?)dto.Perfil.Telefono ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DireccionPerfil", (object?)dto.Perfil.Direccion ?? DBNull.Value);

            try
            {
                await cmd.ExecuteNonQueryAsync();
                return true;
            }
            catch (SqlException ex)
            {
                // Captura los RAISERROR del SP
                throw new Exception($"Error en la base de datos: {ex.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error inesperado en el servidor: {ex.Message}");
            }
        }

        public async Task<LoginUsuarioDto?> LoginAsync(LoginRequestDto login)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            using var cmd = new SqlCommand(Procedimientos.SP_LOGINUSUARIO, cn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@User", login.User);
            cmd.Parameters.AddWithValue("@Pass", login.Pass);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new LoginUsuarioDto
                {
                    UsuarioID = reader.GetInt32(reader.GetOrdinal("UsuarioID")),
                    NombreUsuario = reader.GetString(reader.GetOrdinal("NombreUsuario")),
                    Rol = reader.GetString(reader.GetOrdinal("Rol")),
                    EmpresaID = reader.GetInt32(reader.GetOrdinal("EmpresaID")),
                    Estado = reader.GetBoolean(reader.GetOrdinal("Estado"))
                };
            }

            return null;
        }
    }
}
