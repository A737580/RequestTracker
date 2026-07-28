using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using RequestTracker.Application.Abstractions;

namespace RequestTracker.Infrastructure.Diagnostics;

public class IndexModeManager : IIndexModeManager
{
    private const string DropIndex = @"
        IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Requests_Assignee_Status_DueDate')
            DROP INDEX IX_Requests_Assignee_Status_DueDate ON Requests;";

    private const string CreateBasic = @"
        CREATE NONCLUSTERED INDEX IX_Requests_Assignee_Status_DueDate
        ON Requests (AssigneeId, Status, DueDate);";

    private const string CreateCovering = @"
        CREATE NONCLUSTERED INDEX IX_Requests_Assignee_Status_DueDate
        ON Requests (AssigneeId, Status, DueDate)
        INCLUDE (Number, CreatedDate, Description, AuthorId);";

    private readonly string _connectionString;

    public IndexModeManager(IConfiguration configuration) =>
        _connectionString = configuration.GetConnectionString("Default")!;

    public async Task ApplyAsync(IndexMode mode, CancellationToken ct = default)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(ct);

        await ExecuteAsync(connection, DropIndex, ct);

        var createScript = mode switch
        {
            IndexMode.None => null,
            IndexMode.Basic => CreateBasic,
            IndexMode.Covering => CreateCovering,
            _ => throw new ArgumentOutOfRangeException(nameof(mode))
        };

        if (createScript is not null)
            await ExecuteAsync(connection, createScript, ct);
    }

    private static async Task ExecuteAsync(SqlConnection connection, string sql, CancellationToken ct)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = sql;
        cmd.CommandTimeout = 120; // построение индекса на 1M+ строк может занять время
        await cmd.ExecuteNonQueryAsync(ct);
    }
}