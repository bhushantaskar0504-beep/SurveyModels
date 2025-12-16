using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;

namespace Survey.DATA.Data
{
    public class SqlDbContext
    {
        private readonly string _connectionString;

        public SqlDbContext(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Connection");
        }


        public SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
    