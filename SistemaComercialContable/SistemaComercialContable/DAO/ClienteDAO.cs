using Microsoft.Data.SqlClient;
using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.Data;
using SistemaComercialContable.DTO;
using System.Data;

namespace SistemaComercialContable.DAO
{
    public class ClienteDAO : IClientesDAO
    {
        private readonly ConexionDB _conexion;

        public ClienteDAO(ConexionDB conexion)
        {
            _conexion = conexion;
        }

        public async Task<List<ClienteDto>> ListarClientesAsync(int empresaId)
        {
            var lista = new List<ClienteDto>();
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            string sql = @"SELECT ClienteID, EmpresaID, CuentaID, CodigoContable, 
                              CodigoCliente, NombreCliente, Telefono, Estado 
                       FROM vw_ClientesActivos 
                       WHERE EmpresaID = @EmpresaID";

            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@EmpresaID", empresaId);

            using var dr = await cmd.ExecuteReaderAsync();
            while (await dr.ReadAsync())
            {
                lista.Add(new ClienteDto
                {
                    ClienteID = (int)dr["ClienteID"],
                    EmpresaID = (int)dr["EmpresaID"],
                    CuentaID = (int)dr["CuentaID"],
                    CodigoCliente = dr["CodigoCliente"].ToString() ?? "",
                    NombreCliente = dr["NombreCliente"].ToString() ?? "",
                    Telefono = dr["Telefono"]?.ToString(),
                    Estado = (bool)dr["Estado"]
                });
            }
            return lista;
        }

        public async Task<bool> RegistrarClienteAsync(ClienteCreateDto dto)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            using var cmd = new SqlCommand("sp_InsertarCliente", cn); 
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@EmpresaID", dto.EmpresaID);
            cmd.Parameters.AddWithValue("@CodigoCliente", dto.CodigoCliente);
            cmd.Parameters.AddWithValue("@NombreCliente", dto.NombreCliente);
            cmd.Parameters.AddWithValue("@Telefono", (object?)dto.Telefono ?? DBNull.Value);

            await cmd.ExecuteNonQueryAsync();
            return true;
        }

        public async Task<bool> ActualizarClienteAsync(int clienteId, ClienteUpdateDto dto)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            using var cmd = new SqlCommand("sp_ActualizarCliente", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ClienteID", clienteId);
            cmd.Parameters.AddWithValue("@CodigoCliente", dto.CodigoCliente);
            cmd.Parameters.AddWithValue("@NombreCliente", dto.NombreCliente);
            cmd.Parameters.AddWithValue("@Telefono", (object?)dto.Telefono ?? DBNull.Value);

            await cmd.ExecuteNonQueryAsync();
            return true;
        }


        public async Task<bool> DeshabilitarClienteAsync(int clienteId)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            using var cmd = new SqlCommand("sp_DeshabilitarClienteCompleto", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ClienteID", clienteId);

            await cmd.ExecuteNonQueryAsync();
            return true;
        }
    }
}
