using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using RequestTracker.Infrastructure.Persistence;

namespace RequestTracker.Tools.Commands;

public static class MigrateCommand
{
    public static async Task<int> RunAsync(string connectionString)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        await using var context = new AppDbContext(options);

        Console.WriteLine("Применяю миграции...");
        await context.Database.MigrateAsync();
        Console.WriteLine("Готово.");
        return 0;
    }
}