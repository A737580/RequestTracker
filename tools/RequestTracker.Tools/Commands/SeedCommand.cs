using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using Microsoft.Data.SqlClient;
using RequestTracker.Tools.DataGeneration;

namespace RequestTracker.Tools.Commands;

public static class SeedCommand
{
    public static async Task<int> RunAsync(string connectionString, string[] args)
    {
        var employeeCount = GetIntArg(args, "--employees", 1000);
        var requestCount = GetIntArg(args, "--requests", 1_000_000);
        var seed = GetIntArg(args, "--seed", 42);

        Console.WriteLine($"Сотрудников: {employeeCount}, заявок: {requestCount}, seed: {seed}");
        var random = new Random(seed);

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        await SeedDepartmentsAndPositionsAsync(connection);

        var employees = EmployeeGenerator.Generate(employeeCount, random);
        await BulkInsertEmployeesAsync(connection, employees);
        Console.WriteLine($"Сотрудники загружены: {employees.Count}");

        await BulkInsertRequestsAsync(connection, RequestGenerator.Generate(requestCount, employeeCount, random), requestCount);
        Console.WriteLine("Заявки загружены.");

        return 0;
    }

    private static async Task SeedDepartmentsAndPositionsAsync(SqlConnection connection)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Departments";
        var existing = (int)(await cmd.ExecuteScalarAsync())!;
        if (existing > 0)
        {
            Console.WriteLine("Справочники уже заполнены, пропускаю.");
            return;
        }

        foreach (var name in NameBank.Departments)
        {
            await using var insert = connection.CreateCommand();
            insert.CommandText = "INSERT INTO Departments (Name) VALUES (@name)";
            insert.Parameters.AddWithValue("@name", name);
            await insert.ExecuteNonQueryAsync();
        }

        foreach (var name in NameBank.Positions)
        {
            await using var insert = connection.CreateCommand();
            insert.CommandText = "INSERT INTO Positions (Name) VALUES (@name)";
            insert.Parameters.AddWithValue("@name", name);
            await insert.ExecuteNonQueryAsync();
        }
    }

private static async Task BulkInsertEmployeesAsync(SqlConnection connection, List<EmployeeRow> employees)
{
    var table = new DataTable();
    table.Columns.Add("Id", typeof(int));
    table.Columns.Add("FullName", typeof(string));
    table.Columns.Add("DepartmentId", typeof(int));
    table.Columns.Add("PositionId", typeof(int));

    foreach (var e in employees)
        table.Rows.Add(e.Id, e.FullName, e.DepartmentId, e.PositionId);

    using var bulk = new SqlBulkCopy(connection, SqlBulkCopyOptions.KeepIdentity, null) 
    { 
        DestinationTableName = "Employees", 
        BatchSize = 5000 
    };
    
    bulk.ColumnMappings.Add("Id", "Id");
    bulk.ColumnMappings.Add("FullName", "FullName");
    bulk.ColumnMappings.Add("DepartmentId", "DepartmentId");
    bulk.ColumnMappings.Add("PositionId", "PositionId");

    await bulk.WriteToServerAsync(table);
}
    private static async Task BulkInsertRequestsAsync(
    SqlConnection connection, IEnumerable<RequestRow> rows, int totalCount)
{
    const int batchSize = 20_000;

    using var bulk = new SqlBulkCopy(connection, SqlBulkCopyOptions.KeepIdentity, null) 
    { 
        DestinationTableName = "Requests", 
        BatchSize = batchSize 
    };
    
    bulk.ColumnMappings.Add("Id", "Id");
    bulk.ColumnMappings.Add("Number", "Number");
    bulk.ColumnMappings.Add("CreatedDate", "CreatedDate");
    bulk.ColumnMappings.Add("AuthorId", "AuthorId");
    bulk.ColumnMappings.Add("AssigneeId", "AssigneeId");
    bulk.ColumnMappings.Add("Description", "Description");
    bulk.ColumnMappings.Add("DueDate", "DueDate");
    bulk.ColumnMappings.Add("Status", "Status");

    var table = CreateRequestsSchemaTable();
    var inserted = 0;

    foreach (var row in rows)
    {
        table.Rows.Add(row.Id, row.Number, row.CreatedDate, row.AuthorId, row.AssigneeId,
            row.Description, row.DueDate.ToDateTime(TimeOnly.MinValue), row.Status);

        if (table.Rows.Count == batchSize)
        {
            await bulk.WriteToServerAsync(table);
            inserted += table.Rows.Count;
            table.Clear();
            Console.WriteLine($"  вставлено: {inserted}/{totalCount}");
        }
    }
    
    if (table.Rows.Count > 0)
    {
        await bulk.WriteToServerAsync(table);
        inserted += table.Rows.Count;
    }

    Console.WriteLine($"Итого вставлено: {inserted}");
}

    private static DataTable CreateRequestsSchemaTable()
    {
        var table = new DataTable();
        table.Columns.Add("Id", typeof(long));
        table.Columns.Add("Number", typeof(string));
        table.Columns.Add("CreatedDate", typeof(DateTime));
        table.Columns.Add("AuthorId", typeof(int));
        table.Columns.Add("AssigneeId", typeof(int));
        table.Columns.Add("Description", typeof(string));
        table.Columns.Add("DueDate", typeof(DateTime));
        table.Columns.Add("Status", typeof(int));
        return table;
    }

    private static int GetIntArg(string[] args, string name, int fallback)
    {
        var index = Array.IndexOf(args, name);
        return index >= 0 && index + 1 < args.Length && int.TryParse(args[index + 1], out var value)
            ? value
            : fallback;
    }
}