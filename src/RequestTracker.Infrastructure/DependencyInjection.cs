using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RequestTracker.Application.Abstractions;
using RequestTracker.Infrastructure.Diagnostics;
using RequestTracker.Infrastructure.Persistence;
using RequestTracker.Infrastructure.Repositories;

namespace RequestTracker.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Default")));

        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IRequestRepository, RequestRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<IPositionRepository, PositionRepository>();
        services.AddScoped<IReportRepository, ReportRepository>();
        services.AddScoped<IBenchmarkRunner, BenchmarkRunner>();
        services.AddScoped<IIndexModeManager, IndexModeManager>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();


        return services;
    }
}