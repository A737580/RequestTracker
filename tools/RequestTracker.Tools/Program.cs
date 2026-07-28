using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RequestTracker.Tools.Commands;

if (args.Length == 0)
{
    Console.WriteLine("Usage: dotnet RequestTracker.Tools.dll <migrate|seed|benchmark> [options]");
    return 1;
}

var connectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING")
    ?? "Server=localhost;Database=RequestTrackerDb;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True";

return args[0] switch
{
    "migrate" => await MigrateCommand.RunAsync(connectionString),
    "seed" => await SeedCommand.RunAsync(connectionString, args[1..]),
    "benchmark" => await BenchmarkCommand.RunAsync(connectionString, args[1..]),
    _ => Fail($"Unknown command '{args[0]}'")
};

static int Fail(string message)
{
    Console.Error.WriteLine(message);
    return 1;
}