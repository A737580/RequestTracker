using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using RequestTracker.Application.Reports.Dtos;

namespace RequestTracker.Application.Reports;

public interface IReportService
{
    Task<ReportSummaryDto> GetSummaryAsync(CancellationToken ct = default);
}