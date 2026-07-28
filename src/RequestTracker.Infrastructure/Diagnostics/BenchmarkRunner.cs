using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using RequestTracker.Application.Abstractions;

namespace RequestTracker.Infrastructure.Diagnostics;

public class BenchmarkRunner : IBenchmarkRunner
{
    private const string Query = @"
        SELECT Id, Number, CreatedDate, AuthorId, AssigneeId, Description, DueDate, Status
        FROM Requests
        WHERE AssigneeId = @assigneeId
          AND Status = 2
          AND DueDate < CAST(GETDATE() AS date)
        ORDER BY DueDate;";

    private readonly string _connectionString;

    public BenchmarkRunner(IConfiguration configuration) =>
        _connectionString = configuration.GetConnectionString("Default")!;

    public async Task<BenchmarkSummary> RunAsync(int assigneeId, int runs, CancellationToken ct = default)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(ct);

        // прогрев — не учитывается в статистике
        await ExecuteAsync(connection, assigneeId, ct);

        var results = new List<BenchmarkRunResult>();
        var lastRowCount = 0;

        for (var i = 1; i <= runs; i++)
        {
            var sw = Stopwatch.StartNew();
            lastRowCount = await ExecuteAsync(connection, assigneeId, ct);
            sw.Stop();
            results.Add(new BenchmarkRunResult(i, sw.Elapsed.TotalMilliseconds, lastRowCount));
        }

        var timings = results.Select(r => r.ElapsedMs).ToList();
        return new BenchmarkSummary(results, timings.Min(), timings.Average(), timings.Max(), lastRowCount);
    }

    private static async Task<int> ExecuteAsync(SqlConnection connection, int assigneeId, CancellationToken ct)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = Query;
        cmd.Parameters.AddWithValue("@assigneeId", assigneeId);

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        var count = 0;
        while (await reader.ReadAsync(ct)) count++;
        return count;
    }
}