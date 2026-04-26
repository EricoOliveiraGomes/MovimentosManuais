using System.Data;
using Microsoft.Data.SqlClient;
using MovimentosManuais.CrossCutting.Entities;
using MovimentosManuais.Domain.Repositories;
using MovimentosManuais.Infrastructure.Data;

namespace MovimentosManuais.Infrastructure.Repositories;

public sealed class ProductRepository(ISqlConnectionFactory connectionFactory) : IProductRepository
{
    private const string ActiveProductsSql = """
        SELECT
            COD_PRODUTO,
            DES_PRODUTO,
            STA_STATUS
        FROM dbo.PRODUTO
        WHERE ISNULL(STA_STATUS, 'A') <> 'I'
        ORDER BY COALESCE(DES_PRODUTO, COD_PRODUTO), COD_PRODUTO;
        """;

    private const string ProductByCodeSql = """
        SELECT
            COD_PRODUTO,
            DES_PRODUTO,
            STA_STATUS
        FROM dbo.PRODUTO
        WHERE COD_PRODUTO = @COD_PRODUTO;
        """;

    private readonly ISqlConnectionFactory _connectionFactory = connectionFactory;

    public async Task<IReadOnlyCollection<Product>> GetActiveProductsAsync(CancellationToken cancellationToken = default)
    {
        var products = new List<Product>();

        await using var connection = _connectionFactory.CreateConnection();
        await using var command = new SqlCommand(ActiveProductsSql, connection);
        command.CommandType = CommandType.Text;

        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            products.Add(MapProduct(reader));
        }

        return products;
    }

    public async Task<Product?> GetByCodeAsync(string productCode, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(productCode))
        {
            return null;
        }

        await using var connection = _connectionFactory.CreateConnection();
        await using var command = new SqlCommand(ProductByCodeSql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.Add(CreateStringParameter("@COD_PRODUTO", SqlDbType.Char, 4, productCode.Trim()));

        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return MapProduct(reader);
    }

    private static Product MapProduct(SqlDataReader reader)
    {
        return new Product
        {
            Code = reader.GetString(0).Trim(),
            Description = reader.IsDBNull(1) ? null : reader.GetString(1).Trim(),
            Status = reader.IsDBNull(2) ? null : reader.GetString(2).Trim()
        };
    }

    private static SqlParameter CreateStringParameter(string name, SqlDbType sqlDbType, int size, string value)
    {
        return new SqlParameter(name, sqlDbType, size)
        {
            Value = value
        };
    }
}
