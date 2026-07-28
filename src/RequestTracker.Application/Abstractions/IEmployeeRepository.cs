using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using RequestTracker.Domain.Employees;


namespace RequestTracker.Application.Abstractions;

public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<bool> ExistsAsync(int id, CancellationToken ct = default);
    Task AddAsync(Employee employee, CancellationToken ct = default);

    Task<(IReadOnlyList<EmployeeListItem> Items, int TotalCount)> GetAllAsync(
        int? departmentId, int skip, int take, CancellationToken ct = default);

    Task<EmployeeSummary?> GetSummaryAsync(int id, CancellationToken ct = default);
}

public record EmployeeListItem(int Id, string FullName, string DepartmentName, string PositionName);
public record EmployeeSummary(string FullName, string DepartmentName);