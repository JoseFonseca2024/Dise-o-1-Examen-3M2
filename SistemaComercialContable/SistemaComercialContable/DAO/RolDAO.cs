using Microsoft.Data.SqlClient;
using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.Data;
using SistemaComercialContable.DTO;

namespace SistemaComercialContable.DAO
{
    public class RolDAO : IRolDAO
    {
        private readonly ConexionDB _conexion;

        public RolDAO(ConexionDB conexion)
        {
            _conexion = conexion;
        }

        public async Task<List<RolesDto>> ObtenerRolesAsync()
        {
            var lista = new List<RolesDto>();
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            string query = @"SELECT RolID, NombreRol FROM Roles";

            using var cmd = new SqlCommand(query, cn);

            using var dr = await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                lista.Add(new RolesDto
                {
                    RolID = (int)dr["RolID"],
                    NombreRol = dr["NombreRol"].ToString()!,
                });
            }

            return lista;
        }
    }
}
