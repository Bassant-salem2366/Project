using Microsoft.Data.SqlClient;

namespace ParkingSystem.Data
{
    public class SqlConnectionFactory
    {
        private readonly string _connectionString;

        public SqlConnectionFactory(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ParkingDb")
                ?? throw new InvalidOperationException("Connection string 'ParkingDb' not found in appsettings.json.");
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}