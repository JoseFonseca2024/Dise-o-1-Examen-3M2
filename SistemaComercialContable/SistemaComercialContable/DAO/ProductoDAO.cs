using Microsoft.Data.SqlClient;
using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.Data;
using SistemaComercialContable.DTO.Inventario;
using SistemaComercialContable.Models;
using System.Data;

namespace SistemaComercialContable.DAO
{
    public class ProductoDAO : IProductoDAO
    {
        private readonly ConexionDB _conexion;
        public ProductoDAO(ConexionDB conexion) => _conexion = conexion;

        public async Task<bool> InsertarAsync(ProductoCreateDto dto)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();
            using var cmd = new SqlCommand(Procedimientos.SP_INSERTARPRODUCTO, cn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@CategoriaId", dto.CategoriaID);
            cmd.Parameters.AddWithValue("@EmpresaId", dto.EmpresaID);     
            cmd.Parameters.AddWithValue("@Codigo", dto.CodigoProducto);
            cmd.Parameters.AddWithValue("@Nombre", dto.NombreProducto);
            cmd.Parameters.AddWithValue("@PrecioVenta", dto.Precio);
            cmd.Parameters.AddWithValue("@CostoPromedio", dto.CostoPromedio);
            cmd.Parameters.AddWithValue("@Imagen", (object?)dto.ImagenProducto ?? DBNull.Value);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<List<ProductoDto>> ListarProductosAsync(int empresaId)
        {
            var lista = new List<ProductoDto>();
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();

            string query = @"SELECT *
                                FROM vw_ProductosPorEmpresa
                                WHERE EmpresaID = @empId;"
            ;

            using var cmd = new SqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@empId", empresaId);

            using var dr = await cmd.ExecuteReaderAsync();
            while (await dr.ReadAsync())
            {
                lista.Add(new ProductoDto
                {
                    ProductoID = (int)dr["ProductoID"],
                    CategoriaID = (int)dr["CategoriaID"],
                    CuentaID = (int)dr["CuentaID"],
                    CodigoProducto = dr["CodigoProducto"].ToString()!,
                    NombreProducto = dr["NombreProducto"].ToString()!,
                    Precio = (decimal)dr["Precio"],
                    CostoPromedio = (decimal)dr["CostoPromedio"],
                    Estado = (bool)dr["Estado"],
                    ImagenProducto = dr["ImagenProducto"]?.ToString()
                });
            }
            return lista;
        }

        public async Task<bool> ActualizarAsync(int productoId, ProductoUpdateDto dto)
        {
            using var cn = _conexion.GetSqlConnection();
            await cn.OpenAsync();
            using var cmd = new SqlCommand("sp_ActualizarProducto", cn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@ProductoId", productoId);
            cmd.Parameters.AddWithValue("@CategoriaId", dto.CategoriaID);
            cmd.Parameters.AddWithValue("@Codigo", dto.CodigoProducto);
            cmd.Parameters.AddWithValue("@Nombre", dto.NombreProducto);
            cmd.Parameters.AddWithValue("@PrecioVenta", dto.Precio);
            cmd.Parameters.AddWithValue("@CostoPromedio", dto.CostoPromedio);
            cmd.Parameters.AddWithValue("@Imagen", (object?)dto.ImagenProducto ?? DBNull.Value);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> EliminarLogicoAsync(int productoId)
        {
            using var cn = _conexion.GetSqlConnection();

            await cn.OpenAsync();

            using var cmd = new SqlCommand("sp_EliminarProducto", cn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@ProductoId", productoId);

            await cmd.ExecuteNonQueryAsync();

            return true;
        }

        public async Task<List<InventarioSucursalDto>>
    ObtenerInventarioSucursalAsync(int sucursalId)
        {
            var lista = new List<InventarioSucursalDto>();

            using var cn = _conexion.GetSqlConnection();

            await cn.OpenAsync();

            using var cmd = new SqlCommand(
                "sp_ObtenerInventarioSucursal",
                cn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue(
                "@SucursalId",
                sucursalId);

            using var dr = await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                lista.Add(new InventarioSucursalDto
                {
                    InventarioSucursalID =
                        (int)dr["InventarioSucursalID"],

                    SucursalID =
                        (int)dr["SucursalID"],

                    ProductoID =
                        (int)dr["ProductoID"],

                    CodigoProducto =
                        dr["CodigoProducto"].ToString()!,

                    NombreProducto =
                        dr["NombreProducto"].ToString()!,

                    Precio =
                        (decimal)dr["Precio"],

                    CostoPromedio =
                        (decimal)dr["CostoPromedio"],

                    StockActual =
                        (int)dr["StockActual"],

                    StockMinimo =
                        (int)dr["StockMinimo"],

                    StockMaximo =
                        dr["StockMaximo"] == DBNull.Value
                        ? null
                        : (int?)dr["StockMaximo"],

                    FechaActualizacion =
                        (DateTime)dr["FechaActualizacion"]
                });
            }

            return lista;
        }

        public async Task<bool>
    InicializarStockAsync(
        InicializarStockDto dto)
        {
            using var cn = _conexion.GetSqlConnection();

            await cn.OpenAsync();

            using var cmd = new SqlCommand(
                "sp_InicializarStockProducto",
                cn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue(
                "@SucursalId",
                dto.SucursalID);

            cmd.Parameters.AddWithValue(
                "@ProductoId",
                dto.ProductoID);

            cmd.Parameters.AddWithValue(
                "@CantidadInicial",
                dto.CantidadInicial);

            cmd.Parameters.AddWithValue(
                "@Observacion",
                (object?)dto.Observacion ?? DBNull.Value);

            await cmd.ExecuteNonQueryAsync();

            return true;
        }

        public async Task<bool>
    ActualizarStockConfigAsync(
        int sucursalId,
        int productoId,
        ActualizarStockConfigDto dto)
        {
            using var cn = _conexion.GetSqlConnection();

            await cn.OpenAsync();

            using var cmd = new SqlCommand(
                "sp_ActualizarConfigStock",
                cn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue(
                "@SucursalId",
                sucursalId);

            cmd.Parameters.AddWithValue(
                "@ProductoId",
                productoId);

            cmd.Parameters.AddWithValue(
                "@StockMinimo",
                dto.StockMinimo);

            cmd.Parameters.AddWithValue(
                "@StockMaximo",
                (object?)dto.StockMaximo ?? DBNull.Value);

            await cmd.ExecuteNonQueryAsync();

            return true;
        }


    }
}
