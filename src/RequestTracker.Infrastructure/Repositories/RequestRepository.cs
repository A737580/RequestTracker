using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using RequestTracker.Application.Abstractions;
using RequestTracker.Application.Requests;
using RequestTracker.Domain.Requests;
using RequestTracker.Infrastructure.Persistence;

namespace RequestTracker.Infrastructure.Repositories;

public class RequestRepository : IRequestRepository
{
    private readonly AppDbContext _context;

    public RequestRepository(AppDbContext context) => _context = context;

    public Task<Request?> GetByIdAsync(long id, CancellationToken ct = default) =>
        _context.Requests.FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task AddAsync(Request request, CancellationToken ct = default) =>
        await _context.Requests.AddAsync(request, ct);

    public async Task<(IReadOnlyList<RequestListItem> Items, int TotalCount)> GetFilteredAsync(
        RequestFilter filter, int skip, int take, CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var query = _context.Requests.AsNoTracking()
            .Join(_context.Employees, r => r.AssigneeId, e => e.Id, (r, e) => new { r, Assignee = e })
            .Join(_context.Employees, x => x.r.AuthorId, e => e.Id, (x, author) => new { x.r, x.Assignee, Author = author })
            .AsQueryable();

        if (filter.Status is not null)
            query = query.Where(x => x.r.Status == filter.Status);

        if (filter.AssigneeId is not null)
            query = query.Where(x => x.r.AssigneeId == filter.AssigneeId);

        if (filter.DepartmentId is not null)
            query = query.Where(x => x.Assignee.DepartmentId == filter.DepartmentId);

        if (filter.OnlyOverdue)
            query = query.Where(x => x.r.Status != RequestStatus.Done && x.r.DueDate < today);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(x => x.r.DueDate)
            .Skip(skip)
            .Take(take)
            .Select(x => new RequestListItem(
                x.r.Id, x.r.Number, x.r.CreatedDate,
                x.Author.FullName, x.r.AssigneeId, x.Assignee.FullName,
                x.Assignee.Department.Name, x.r.Description, x.r.DueDate, x.r.Status,
                x.r.Status != RequestStatus.Done && x.r.DueDate < today))
            .ToListAsync(ct);

        return (items, totalCount);
    }
}