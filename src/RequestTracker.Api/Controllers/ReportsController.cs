using Microsoft.AspNetCore.Mvc;
using RequestTracker.Application.Reports;
using RequestTracker.Application.Reports.Dtos;

namespace RequestTracker.Api.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService) => _reportService = reportService;

    [HttpGet("summary")]
    public async Task<ActionResult<ReportSummaryDto>> GetSummary(CancellationToken ct)
    {
        var summary = await _reportService.GetSummaryAsync(ct);
        return Ok(summary);
    }
}