using RequestTracker.Application.Employees.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestTracker.Application.Abstractions;

public interface IDepartmentRepository
{
    Task<bool> ExistsAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<DepartmentDto>> GetAllAsync(CancellationToken ct = default);
    Task<string?> GetNameAsync(int id, CancellationToken ct = default);
}