using Microsoft.EntityFrameworkCore;
using RequestTracker.Application.Abstractions;
using RequestTracker.Application.Reports.Dtos;
using RequestTracker.Domain.Requests;
using RequestTracker.Infrastructure.Persistence;

namespace RequestTracker.Infrastructure.Repositories;

public class ReportRepository : IReportRepository
{
    private readonly AppDbContext _context;
    public ReportRepository(AppDbContext context) => _context = context;

    public async Task<IReadOnlyList<StatusCountDto>> GetCountsByStatusAsync(CancellationToken ct = default) =>
        await _context.Requests
            .AsNoTracking()
            .GroupBy(r => r.Status)
            .Select(g => new StatusCountDto(g.Key, g.Count()))
            .ToListAsync(ct);

    public Task<int> GetOverdueCountAsync(CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return _context.Requests
            .AsNoTracking()
            .CountAsync(r => r.Status != RequestStatus.Done && r.DueDate < today, ct);
    }

    public async Task<IReadOnlyList<AssigneeCompletedCountDto>> GetCompletedCountsByAssigneeAsync(
        CancellationToken ct = default)
    {
        var counts = await _context.Requests
            .AsNoTracking()
            .Where(r => r.Status == RequestStatus.Done)
            .GroupBy(r => r.AssigneeId)
            .Select(g => new { AssigneeId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ToListAsync(ct);

        if (counts.Count == 0)
            return Array.Empty<AssigneeCompletedCountDto>();

        var assigneeIds = counts.Select(c => c.AssigneeId).ToList();
        var names = await _context.Employees
            .AsNoTracking()
            .Where(e => assigneeIds.Contains(e.Id))
            .Select(e => new { e.Id, e.FullName })
            .ToDictionaryAsync(e => e.Id, e => e.FullName, ct);

        return counts
            .Select(c => new AssigneeCompletedCountDto(
                c.AssigneeId,
                names.TryGetValue(c.AssigneeId, out var name) ? name : "—",
                c.Count))
            .ToList();
    }
}