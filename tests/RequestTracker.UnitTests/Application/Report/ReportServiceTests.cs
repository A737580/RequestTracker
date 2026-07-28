using FluentAssertions;
using Moq;
using RequestTracker.Application.Abstractions;
using RequestTracker.Application.Reports;
using RequestTracker.Application.Reports.Dtos;
using RequestTracker.Domain.Requests;
using Xunit;

namespace RequestTracker.UnitTests.Application.Reports;

public class ReportServiceTests
{
    private readonly Mock<IReportRepository> _reportRepository = new();
    private readonly ReportService _sut;

    public ReportServiceTests() => _sut = new ReportService(_reportRepository.Object);

    [Fact]
    public async Task GetSummaryAsync_combines_all_three_aggregates()
    {
        _reportRepository.Setup(r => r.GetCountsByStatusAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<StatusCountDto> { new(RequestStatus.New, 10), new(RequestStatus.Done, 5) });
        _reportRepository.Setup(r => r.GetOverdueCountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(3);
        _reportRepository.Setup(r => r.GetCompletedCountsByAssigneeAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<AssigneeCompletedCountDto> { new(1, "Иванов Иван", 5) });

        var result = await _sut.GetSummaryAsync();

        result.ByStatus.Should().HaveCount(2);
        result.OverdueCount.Should().Be(3);
        result.CompletedByAssignee.Should().ContainSingle(x => x.AssigneeName == "Иванов Иван" && x.CompletedCount == 5);
    }
    [Fact]
    public async Task GetSummaryAsync_returns_empty_completed_list_when_no_requests_are_done()
    {
        _reportRepository.Setup(r => r.GetCountsByStatusAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<StatusCountDto> { new(RequestStatus.New, 5) });
        _reportRepository.Setup(r => r.GetOverdueCountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        _reportRepository.Setup(r => r.GetCompletedCountsByAssigneeAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<AssigneeCompletedCountDto>());

        var result = await _sut.GetSummaryAsync();

        result.CompletedByAssignee.Should().BeEmpty();
        result.OverdueCount.Should().Be(0);
    }

    [Fact]
    public async Task GetSummaryAsync_calls_all_three_repository_methods_exactly_once()
    {
        _reportRepository.Setup(r => r.GetCountsByStatusAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<StatusCountDto>());
        _reportRepository.Setup(r => r.GetOverdueCountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        _reportRepository.Setup(r => r.GetCompletedCountsByAssigneeAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<AssigneeCompletedCountDto>());

        await _sut.GetSummaryAsync();

        _reportRepository.Verify(r => r.GetCountsByStatusAsync(It.IsAny<CancellationToken>()), Times.Once);
        _reportRepository.Verify(r => r.GetOverdueCountAsync(It.IsAny<CancellationToken>()), Times.Once);
        _reportRepository.Verify(r => r.GetCompletedCountsByAssigneeAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}