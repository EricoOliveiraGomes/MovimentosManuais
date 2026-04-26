using Microsoft.Data.SqlClient;

namespace MovimentosManuais.Infrastructure.Data;

public sealed class SqlConnectionFactory(string connectionString) : ISqlConnectionFactory
{
    private readonly string _connectionString = connectionString;

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}
