using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using RequestTracker.Application.Reports.Dtos;

namespace RequestTracker.Application.Abstractions;

public interface IReportRepository
{
    Task<IReadOnlyList<StatusCountDto>> GetCountsByStatusAsync(CancellationToken ct = default);
    Task<int> GetOverdueCountAsync(CancellationToken ct = default);
    Task<IReadOnlyList<AssigneeCompletedCountDto>> GetCompletedCountsByAssigneeAsync(CancellationToken ct = default);
}