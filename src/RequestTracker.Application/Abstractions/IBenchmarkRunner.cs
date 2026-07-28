using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestTracker.Application.Abstractions;

public record BenchmarkRunResult(int RunNumber, double ElapsedMs, int RowCount);

public record BenchmarkSummary(
    IReadOnlyList<BenchmarkRunResult> Runs,
    double MinMs, double AvgMs, double MaxMs, int RowCount);

public interface IBenchmarkRunner
{
    Task<BenchmarkSummary> RunAsync(int assigneeId, int runs, CancellationToken ct = default);
}