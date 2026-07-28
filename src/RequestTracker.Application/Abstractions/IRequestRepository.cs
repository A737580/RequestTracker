using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RequestTracker.Application.Requests;
using RequestTracker.Domain.Requests;

namespace RequestTracker.Application.Abstractions;

public interface IRequestRepository
{
    Task<Request?> GetByIdAsync(long id, CancellationToken ct = default);

    Task AddAsync(Request request, CancellationToken ct = default);

    /// <summary>
    /// Возвращает уже спроецированные строки (без загрузки полных сущностей) —
    /// важно при 1M+ записях, подробнее обсудим на шаге оптимизации.
    /// </summary>
    Task<(IReadOnlyList<RequestListItem> Items, int TotalCount)> GetFilteredAsync(
        RequestFilter filter, int skip, int take, CancellationToken ct = default);
}

public record RequestListItem(
    long Id,
    string Number,
    DateTime CreatedDate,
    string AuthorName,
    int AssigneeId,
    string AssigneeName,
    string DepartmentName,
    string Description,
    DateOnly DueDate,
    RequestStatus Status,
    bool IsOverdue);