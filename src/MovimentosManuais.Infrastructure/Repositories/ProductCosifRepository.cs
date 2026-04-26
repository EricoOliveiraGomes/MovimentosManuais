using System.Data;
using Microsoft.Data.SqlClient;
using MovimentosManuais.CrossCutting.Entities;
using MovimentosManuais.Domain.Repositories;
using MovimentosManuais.Infrastructure.Data;

namespace MovimentosManuais.Infrastructure.Repositories;

public sealed class ProductCosifRepository(ISqlConnectionFactory connectionFactory) : IProductCosifRepository
{
    private const string ProductCosifsSql = """
        SELECT
            COD_PRODUTO,
            COD_COSIF,
            COD_CLASSIFICACAO,
            STA_STATUS
        FROM dbo.PRODUTO_COSIF
        WHERE COD_PRODUTO = @COD_PRODUTO
          AND ISNULL(STA_STATUS, 'A') <> 'I'
        ORDER BY COD_COSIF;
        """;

    private const string ProductCosifByIdsSql = """
        SELECT
            COD_PRODUTO,
            COD_COSIF,
            COD_CLASSIFICACAO,
            STA_STATUS
        FROM dbo.PRODUTO_COSIF
        WHERE COD_PRODUTO = @COD_PRODUTO
          AND COD_COSIF = @COD_COSIF;
        """;

    private readonly ISqlConnectionFactory _connectionFactory = connectionFactory;

    public async Task<IReadOnlyCollection<ProductCosif>> GetByProductCodeAsync(
        string productCode,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(productCode))
        {
            return Array.Empty<ProductCosif>();
        }

        var cosifs = new List<ProductCosif>();

        await using var connection = _connectionFactory.CreateConnection();
        await using var command = new SqlCommand(ProductCosifsSql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.Add(CreateStringParameter("@COD_PRODUTO", SqlDbType.Char, 4, productCode.Trim()));

        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            cosifs.Add(MapProductCosif(reader));
        }

        return cosifs;
    }

    public async Task<ProductCosif?> GetByIdsAsync(
        string productCode,
        string cosifCode,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(productCode) || string.IsNullOrWhiteSpace(cosifCode))
        {
            return null;
        }

        await using var connection = _connectionFactory.CreateConnection();
        await using var command = new SqlCommand(ProductCosifByIdsSql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.Add(CreateStringParameter("@COD_PRODUTO", SqlDbType.Char, 4, productCode.Trim()));
        command.Parameters.Add(CreateStringParameter("@COD_COSIF", SqlDbType.VarChar, 11, cosifCode.Trim()));

        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return MapProductCosif(reader);
    }

    private static ProductCosif MapProductCosif(SqlDataReader reader)
    {
        return new ProductCosif
        {
            ProductCode = reader.GetString(0).Trim(),
            CosifCode = reader.GetString(1).Trim(),
            Classification = reader.IsDBNull(2) ? null : reader.GetString(2).Trim(),
            Status = reader.IsDBNull(3) ? null : reader.GetString(3).Trim()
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
