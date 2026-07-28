using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using RequestTracker.Application.Requests.Dtos;
using RequestTracker.Domain.Requests;

namespace RequestTracker.Application.Requests;

public interface IRequestService
{
    Task<RequestDto> CreateAsync(CreateRequestDto dto, CancellationToken ct = default);

    Task ChangeStatusAsync(long requestId, RequestStatus newStatus, CancellationToken ct = default);

    Task ChangeAssigneeAsync(long requestId, int newAssigneeId, CancellationToken ct = default);

    Task<(IReadOnlyList<RequestDto> Items, int TotalCount)> GetFilteredAsync(
        RequestFilter filter, int page, int pageSize, CancellationToken ct = default);
}