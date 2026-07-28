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

public class PositionRepository : IPositionRepository
{
    private readonly AppDbContext _context;
    public PositionRepository(AppDbContext context) => _context = context;

    public Task<bool> ExistsAsync(int id, CancellationToken ct = default) =>
        _context.Positions.AnyAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<PositionDto>> GetAllAsync(CancellationToken ct = default) =>
    await _context.Positions
        .AsNoTracking()
        .OrderBy(p => p.Name)
        .Select(p => new PositionDto(p.Id, p.Name))
        .ToListAsync(ct);
public Task<string?> GetNameAsync(int id, CancellationToken ct = default) =>
    _context.Positions.AsNoTracking().Where(p => p.Id == id).Select(p => p.Name).FirstOrDefaultAsync(ct);
}