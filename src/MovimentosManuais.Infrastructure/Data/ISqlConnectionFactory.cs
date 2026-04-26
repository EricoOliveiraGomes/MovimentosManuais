using Microsoft.Data.SqlClient;

namespace MovimentosManuais.Infrastructure.Data;

public interface ISqlConnectionFactory
{
    SqlConnection CreateConnection();
}
