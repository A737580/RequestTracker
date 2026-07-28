using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using RequestTracker.Application.Employees.Dtos;

namespace RequestTracker.Application.Employees;

public interface IEmployeeService
{
    Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto, CancellationToken ct = default);

    Task<(IReadOnlyList<EmployeeDto> Items, int TotalCount)> GetAllAsync(
        int? departmentId, int page, int pageSize, CancellationToken ct = default);
}