using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Diagnostics;
using Microsoft.Data.SqlClient;

namespace RequestTracker.Tools.Commands;

public static class BenchmarkCommand
{
    private const string Query = @"
        SELECT Id, Number, CreatedDate, AuthorId, AssigneeId, Description, DueDate, Status
        FROM Requests
        WHERE AssigneeId = @assigneeId
          AND Status = 2 -- InProgress
          AND DueDate < CAST(GETDATE() AS date)
        ORDER BY DueDate;";

    public static async Task<int> RunAsync(string connectionString, string[] args)
    {
        var assigneeId = GetIntArg(args, "--assignee-id", 1);
        var runs = GetIntArg(args, "--runs", 10);

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        // прогрев — первый вызов может включать компиляцию плана и холодный кэш буферов
        await ExecuteAsync(connection, assigneeId);

        var timings = new List<double>();
        var rowCount = 0;

        for (var i = 0; i < runs; i++)
        {
            var sw = Stopwatch.StartNew();
            rowCount = await ExecuteAsync(connection, assigneeId);
            sw.Stop();
            timings.Add(sw.Elapsed.TotalMilliseconds);
            Console.WriteLine($"Прогон {i + 1}: {sw.Elapsed.TotalMilliseconds:F1} мс, строк: {rowCount}");
        }

        Console.WriteLine("---");
        Console.WriteLine($"Мин: {timings.Min():F1} мс, Макс: {timings.Max():F1} мс, Среднее: {timings.Average():F1} мс");
        return 0;
    }

    private static async Task<int> ExecuteAsync(SqlConnection connection, int assigneeId)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = Query;
        cmd.Parameters.AddWithValue("@assigneeId", assigneeId);

        await using var reader = await cmd.ExecuteReaderAsync();
        var count = 0;
        while (await reader.ReadAsync()) count++;
        return count;
    }

    private static int GetIntArg(string[] args, string name, int fallback)
    {
        var index = Array.IndexOf(args, name);
        return index >= 0 && index + 1 < args.Length && int.TryParse(args[index + 1], out var value)
            ? value : fallback;
    }
}