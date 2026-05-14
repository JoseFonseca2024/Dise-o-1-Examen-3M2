using Microsoft.Data.SqlClient;

namespace SistemaComercialContable.Data
{
    public class ConexionDB
    {
        private readonly string _cadenaSQL;

        public ConexionDB(IConfiguration configuration)
        {
            _cadenaSQL = configuration.GetConnectionString("CadenaSQL")!;
        }

        public SqlConnection GetSqlConnection()
        {
            return new SqlConnection(_cadenaSQL);
        }
    }
}
