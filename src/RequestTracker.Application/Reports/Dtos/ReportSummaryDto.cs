using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using RequestTracker.Domain.Requests;

namespace RequestTracker.Application.Reports.Dtos;

public record StatusCountDto(RequestStatus Status, int Count);

public record AssigneeCompletedCountDto(int AssigneeId, string AssigneeName, int CompletedCount);

public record ReportSummaryDto(
    IReadOnlyList<StatusCountDto> ByStatus,
    int OverdueCount,
    IReadOnlyList<AssigneeCompletedCountDto> CompletedByAssignee);