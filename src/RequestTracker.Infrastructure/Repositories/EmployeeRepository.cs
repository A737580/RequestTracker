using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using RequestTracker.Application.Abstractions;
using RequestTracker.Domain.Employees;
using RequestTracker.Infrastructure.Persistence;

namespace RequestTracker.Infrastructure.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _context;

    public EmployeeRepository(AppDbContext context) => _context = context;

    public Task<Employee?> GetByIdAsync(int id, CancellationToken ct = default) =>
        _context.Employees
            .Include(e => e.Department)
            .Include(e => e.Position)
            .FirstOrDefaultAsync(e => e.Id == id, ct);

    public Task<bool> ExistsAsync(int id, CancellationToken ct = default) =>
        _context.Employees.AnyAsync(e => e.Id == id, ct);

    public async Task AddAsync(Employee employee, CancellationToken ct = default) =>
    await _context.Employees.AddAsync(employee, ct);

    public async Task<(IReadOnlyList<EmployeeListItem> Items, int TotalCount)> GetAllAsync(
        int? departmentId, int skip, int take, CancellationToken ct = default)
    {
        var query = _context.Employees.AsNoTracking().AsQueryable();

        if (departmentId is not null)
            query = query.Where(e => e.DepartmentId == departmentId);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(e => e.FullName)
            .Skip(skip)
            .Take(take)
            .Select(e => new EmployeeListItem(e.Id, e.FullName, e.Department.Name, e.Position.Name))
            .ToListAsync(ct);

        return (items, total);
    }

    public Task<EmployeeSummary?> GetSummaryAsync(int id, CancellationToken ct = default) =>
    _context.Employees
        .AsNoTracking()
        .Where(e => e.Id == id)
        .Select(e => new EmployeeSummary(e.FullName, e.Department.Name))
        .FirstOrDefaultAsync(ct);
}