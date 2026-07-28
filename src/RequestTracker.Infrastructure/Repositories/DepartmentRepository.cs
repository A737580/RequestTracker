using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RequestTracker.Application.Abstractions;
using RequestTracker.Application.Employees.Dtos;
using RequestTracker.Infrastructure.Persistence;

namespace RequestTracker.Infrastructure.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly AppDbContext _context;
    public DepartmentRepository(AppDbContext context) => _context = context;

    public Task<bool> ExistsAsync(int id, CancellationToken ct = default) =>
        _context.Departments.AnyAsync(d => d.Id == id, ct);
    public async Task<IReadOnlyList<DepartmentDto>> GetAllAsync(CancellationToken ct = default) =>
    await _context.Departments
        .AsNoTracking()
        .OrderBy(d => d.Name)
        .Select(d => new DepartmentDto(d.Id, d.Name))
        .ToListAsync(ct);
public Task<string?> GetNameAsync(int id, CancellationToken ct = default) =>
    _context.Departments.AsNoTracking().Where(d => d.Id == id).Select(d => d.Name).FirstOrDefaultAsync(ct);
}