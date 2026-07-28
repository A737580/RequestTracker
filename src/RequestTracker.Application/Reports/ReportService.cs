using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using RequestTracker.Application.Abstractions;
using RequestTracker.Application.Reports.Dtos;

namespace RequestTracker.Application.Reports;

public class ReportService : IReportService
{
    private readonly IReportRepository _reportRepository;

    public ReportService(IReportRepository reportRepository) => _reportRepository = reportRepository;

    public async Task<ReportSummaryDto> GetSummaryAsync(CancellationToken ct = default)
    {
        var byStatus = await _reportRepository.GetCountsByStatusAsync(ct);
        var overdueCount = await _reportRepository.GetOverdueCountAsync(ct);
        var completedByAssignee = await _reportRepository.GetCompletedCountsByAssigneeAsync(ct);

        return new ReportSummaryDto(byStatus, overdueCount, completedByAssignee);
    }
}