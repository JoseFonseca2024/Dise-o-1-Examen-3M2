using Microsoft.Data.SqlClient;
using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.Data;
using SistemaComercialContable.DTO;
using System.Data;

namespace SistemaComercialContable.DAO
{
    public class CategoriaDAO : ICategoriaDAO
    {
        private readonly ConexionDB _conexion;
        public CategoriaDAO(ConexionDB conexion) => _conexion = conexion;

        public async Task<List<CategoriaDto>> ListarPorEmpresaAsync(int empresaId)
        {
            var lista = new List<CategoriaDto>();
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            string query = "SELECT * FROM vw_CategoriasPorEmpresa WHERE EmpresaID = @empId";
            using var cmd = new SqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@empId", empresaId);

            using var dr = await cmd.ExecuteReaderAsync();
            while (await dr.ReadAsync())
            {
                lista.Add(new CategoriaDto
                {
                    CategoriaID = (int)dr["CategoriaID"],
                    EmpresaID = (int)dr["EmpresaID"],
                    NombreCategoria = dr["NombreCategoria"].ToString()!,
                    Descripcion = dr["Descripcion"]?.ToString()
                });
            }
            return lista;
        }

        public async Task<bool> InsertarAsync(CategoriaCreateDto dto)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();
            using var cmd = new SqlCommand("sp_InsertarCategoria", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@EmpresaId", dto.EmpresaID);
            cmd.Parameters.AddWithValue("@Nombre", dto.NombreCategoria);
            cmd.Parameters.AddWithValue("@Descripcion", (object?)dto.Descripcion ?? DBNull.Value);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> ActualizarAsync(int categoriaId, CategoriaUpdateDto dto)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();
            using var cmd = new SqlCommand("sp_ActualizarCategoria", cn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@CategoriaId", categoriaId);
            cmd.Parameters.AddWithValue("@Nombre", dto.NombreCategoria);
            cmd.Parameters.AddWithValue("@Descripcion", (object?)dto.Descripcion ?? DBNull.Value);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> EliminarAsync(int categoriaId)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();
            // Intento de eliminación física
            string query = "DELETE FROM Categorias WHERE CategoriaID = @id";
            using var cmd = new SqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@id", categoriaId);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}
