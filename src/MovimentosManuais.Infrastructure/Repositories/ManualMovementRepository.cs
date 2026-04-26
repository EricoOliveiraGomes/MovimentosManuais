using System.Data;
using Microsoft.Data.SqlClient;
using MovimentosManuais.CrossCutting.Entities;
using MovimentosManuais.CrossCutting.Models;
using MovimentosManuais.Domain.Repositories;
using MovimentosManuais.Infrastructure.Data;

namespace MovimentosManuais.Infrastructure.Repositories;

public sealed class ManualMovementRepository(ISqlConnectionFactory connectionFactory) : IManualMovementRepository
{
    private const string StoredProcedureName = "dbo.usp_ConsultarMovimentosManuais";

    private const string NextLaunchNumberSql = """
        SELECT CAST(ISNULL(MAX(NUM_LANCAMENTO), 0) + 1 AS bigint)
        FROM dbo.MOVIMENTO_MANUAL WITH (UPDLOCK, HOLDLOCK)
        WHERE DAT_MES = @DAT_MES
          AND DAT_ANO = @DAT_ANO;
        """;

    private const string InsertMovementSql = """
        INSERT INTO dbo.MOVIMENTO_MANUAL
        (
            DAT_MES,
            DAT_ANO,
            NUM_LANCAMENTO,
            COD_PRODUTO,
            COD_COSIF,
            DES_DESCRICAO,
            DAT_MOVIMENTO,
            COD_USUARIO,
            VAL_VALOR
        )
        VALUES
        (
            @DAT_MES,
            @DAT_ANO,
            @NUM_LANCAMENTO,
            @COD_PRODUTO,
            @COD_COSIF,
            @DES_DESCRICAO,
            @DAT_MOVIMENTO,
            @COD_USUARIO,
            @VAL_VALOR
        );
        """;

    private readonly ISqlConnectionFactory _connectionFactory = connectionFactory;

    public async Task<IReadOnlyCollection<ManualMovementListItem>> GetManualMovementsAsync(
        int? month = null,
        int? year = null,
        CancellationToken cancellationToken = default)
    {
        var movements = new List<ManualMovementListItem>();

        await using var connection = _connectionFactory.CreateConnection();
        await using var command = new SqlCommand(StoredProcedureName, connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add(CreateNullableNumericParameter("@DAT_MES", SqlDbType.Decimal, 2, 0, month));
        command.Parameters.Add(CreateNullableNumericParameter("@DAT_ANO", SqlDbType.Decimal, 4, 0, year));

        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            movements.Add(new ManualMovementListItem
            {
                Month = reader.GetInt32(0),
                Year = reader.GetInt32(1),
                ProductCode = reader.GetString(2).Trim(),
                ProductDescription = reader.IsDBNull(3) ? string.Empty : reader.GetString(3).Trim(),
                LaunchNumber = reader.GetInt64(4),
                Description = reader.GetString(5).Trim(),
                Value = reader.GetDecimal(6)
            });
        }

        return movements;
    }

    public async Task<long> AddAsync(ManualMovement movement, CancellationToken cancellationToken = default)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(
            IsolationLevel.Serializable,
            cancellationToken);

        try
        {
            var nextLaunchNumber = await GetNextLaunchNumberAsync(
                connection,
                transaction,
                movement.Month,
                movement.Year,
                cancellationToken);

            movement.LaunchNumber = nextLaunchNumber;

            await using var command = new SqlCommand(InsertMovementSql, connection, transaction)
            {
                CommandType = CommandType.Text
            };

            command.Parameters.Add(CreateNullableNumericParameter("@DAT_MES", SqlDbType.Decimal, 2, 0, movement.Month));
            command.Parameters.Add(CreateNullableNumericParameter("@DAT_ANO", SqlDbType.Decimal, 4, 0, movement.Year));
            command.Parameters.Add(CreateNullableNumericParameter("@NUM_LANCAMENTO", SqlDbType.Decimal, 18, 0, movement.LaunchNumber));
            command.Parameters.Add(CreateStringParameter("@COD_PRODUTO", SqlDbType.Char, 4, movement.ProductCode));
            command.Parameters.Add(CreateStringParameter("@COD_COSIF", SqlDbType.VarChar, 11, movement.CosifCode));
            command.Parameters.Add(CreateStringParameter("@DES_DESCRICAO", SqlDbType.VarChar, 50, movement.Description));
            command.Parameters.Add(new SqlParameter("@DAT_MOVIMENTO", SqlDbType.SmallDateTime)
            {
                Value = movement.MovementDate
            });
            command.Parameters.Add(CreateStringParameter("@COD_USUARIO", SqlDbType.VarChar, 15, movement.UserCode));

            var valueParameter = new SqlParameter("@VAL_VALOR", SqlDbType.Decimal)
            {
                Precision = 18,
                Scale = 2,
                Value = movement.Value
            };
            command.Parameters.Add(valueParameter);

            await command.ExecuteNonQueryAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return nextLaunchNumber;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static async Task<long> GetNextLaunchNumberAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        int month,
        int year,
        CancellationToken cancellationToken)
    {
        await using var command = new SqlCommand(NextLaunchNumberSql, connection, transaction)
        {
            CommandType = CommandType.Text
        };

        command.Parameters.Add(CreateNullableNumericParameter("@DAT_MES", SqlDbType.Decimal, 2, 0, month));
        command.Parameters.Add(CreateNullableNumericParameter("@DAT_ANO", SqlDbType.Decimal, 4, 0, year));

        var scalarResult = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt64(scalarResult);
    }

    private static SqlParameter CreateStringParameter(string name, SqlDbType sqlDbType, int size, string value)
    {
        return new SqlParameter(name, sqlDbType, size)
        {
            Value = value.Trim()
        };
    }

    private static SqlParameter CreateNullableNumericParameter(
        string name,
        SqlDbType sqlDbType,
        byte precision,
        byte scale,
        object? value)
    {
        return new SqlParameter(name, sqlDbType)
        {
            Precision = precision,
            Scale = scale,
            Value = value ?? DBNull.Value
        };
    }
}
