using Microsoft.AspNetCore.Mvc;
using RequestTracker.Application.Abstractions;

namespace RequestTracker.Api.Controllers;

[ApiController]
[Route("api/benchmark")]
public class BenchmarkController : ControllerBase
{
    private readonly IBenchmarkRunner _benchmarkRunner;
    private readonly IIndexModeManager _indexModeManager;

    public BenchmarkController(IBenchmarkRunner benchmarkRunner, IIndexModeManager indexModeManager)
    {
        _benchmarkRunner = benchmarkRunner;
        _indexModeManager = indexModeManager;
    }

    [HttpGet]
    public async Task<ActionResult<BenchmarkSummary>> Run(
        [FromQuery] int assigneeId,
        [FromQuery] int runs = 10,
        [FromQuery] string? indexMode = null,
        CancellationToken ct = default)
    {
        if (runs is < 1 or > 50)
            return BadRequest(new { error = "runs должен быть от 1 до 50" });

        if (indexMode is not null)
        {
            if (!Enum.TryParse<IndexMode>(indexMode, ignoreCase: true, out var mode))
                return BadRequest(new { error = "indexMode должен быть: none, basic или covering" });

            await _indexModeManager.ApplyAsync(mode, ct);
        }

        var summary = await _benchmarkRunner.RunAsync(assigneeId, runs, ct);
        return Ok(summary);
    }
}