using Microsoft.OpenApi.Models;
using RequestTracker.Api.Middleware;
using RequestTracker.Application.Employees;
using RequestTracker.Application.Reports;
using RequestTracker.Application.Requests;
using RequestTracker.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Request Tracker API",
        Version = "v1",
        Description = "API для учёта заявок сотрудников — тестовое задание"
    });
});

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<IRequestService, RequestService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IReportService, ReportService>();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:3000", "http://localhost:5173" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactDev", policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Request Tracker API v1");
});

app.UseCors("ReactDev");
app.UseAuthorization();
app.MapControllers();

app.Run();