using System.Data;
using MySqlConnector;

namespace FinanzasApi.Infrastructure;

public class DbConnectionProvider
{
    private readonly string _connectionString;

    public DbConnectionProvider(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    public IDbConnection CreateConnection()
    {
        return new MySqlConnection(_connectionString);
    }
}