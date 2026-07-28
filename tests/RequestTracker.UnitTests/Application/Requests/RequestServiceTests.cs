using FluentAssertions;
using Moq;
using RequestTracker.Application.Abstractions;
using RequestTracker.Application.Common.Exceptions;
using RequestTracker.Application.Requests;
using RequestTracker.Application.Requests.Dtos;
using RequestTracker.Domain.Requests;
using RequestTracker.Domain.Requests.Exceptions;
using Xunit;

namespace RequestTracker.UnitTests.Application.Requests;

public class RequestServiceTests
{
    private readonly Mock<IRequestRepository> _requestRepository = new();
    private readonly Mock<IEmployeeRepository> _employeeRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly RequestService _sut;

    public RequestServiceTests()
    {
        _sut = new RequestService(_requestRepository.Object, _employeeRepository.Object, _unitOfWork.Object);
    }

    [Fact]
    public async Task CreateAsync_creates_request_when_author_and_assignee_exist()
    {
        var dto = new CreateRequestDto(AuthorId: 1, AssigneeId: 2, Description: "Fix bug", DueDate: DateOnly.FromDateTime(DateTime.UtcNow).AddDays(5));

        _employeeRepository.Setup(r => r.ExistsAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _employeeRepository.Setup(r => r.ExistsAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _employeeRepository.Setup(r => r.GetSummaryAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new EmployeeSummary("Иванов Иван", "IT"));
        _employeeRepository.Setup(r => r.GetSummaryAsync(2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new EmployeeSummary("Петров Петр", "IT"));

        var result = await _sut.CreateAsync(dto);

        result.AuthorName.Should().Be("Иванов Иван");
        result.AssigneeName.Should().Be("Петров Петр");
        result.Status.Should().Be(RequestStatus.New);
        result.Number.Should().StartWith("REQ-");
        _requestRepository.Verify(r => r.AddAsync(It.IsAny<Request>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task CreateAsync_throws_NotFound_when_author_does_not_exist()
    {
        var dto = new CreateRequestDto(AuthorId: 1, AssigneeId: 2, Description: "Fix bug", DueDate: DateOnly.FromDateTime(DateTime.UtcNow));
        _employeeRepository.Setup(r => r.ExistsAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var act = () => _sut.CreateAsync(dto);

        await act.Should().ThrowAsync<NotFoundException>();
        _requestRepository.Verify(r => r.AddAsync(It.IsAny<Request>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ChangeStatusAsync_throws_NotFound_when_request_missing()
    {
        _requestRepository.Setup(r => r.GetByIdAsync(42, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Request?)null);

        var act = () => _sut.ChangeStatusAsync(42, RequestStatus.InProgress);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task ChangeStatusAsync_propagates_domain_exception_on_invalid_transition()
    {
        var request = new Request("REQ-000001", 1, 2, "desc", DateOnly.FromDateTime(DateTime.UtcNow));
        _requestRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(request);

        var act = () => _sut.ChangeStatusAsync(1, RequestStatus.Done); // New -> Done напрямую

        await act.Should().ThrowAsync<InvalidStatusTransitionException>();
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ChangeStatusAsync_saves_changes_on_valid_transition()
    {
        var request = new Request("REQ-000001", 1, 2, "desc", DateOnly.FromDateTime(DateTime.UtcNow));
        _requestRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(request);

        await _sut.ChangeStatusAsync(1, RequestStatus.InProgress);

        request.Status.Should().Be(RequestStatus.InProgress);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ChangeAssigneeAsync_throws_NotFound_when_new_assignee_does_not_exist()
    {
        var request = new Request("REQ-000001", 1, 2, "desc", DateOnly.FromDateTime(DateTime.UtcNow));
        _requestRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(request);
        _employeeRepository.Setup(r => r.ExistsAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var act = () => _sut.ChangeAssigneeAsync(1, 99);

        await act.Should().ThrowAsync<NotFoundException>();
        request.AssigneeId.Should().Be(2); // не изменился
    }

    [Fact]
    public async Task ChangeAssigneeAsync_updates_assignee_when_valid()
    {
        var request = new Request("REQ-000001", 1, 2, "desc", DateOnly.FromDateTime(DateTime.UtcNow));
        _requestRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(request);
        _employeeRepository.Setup(r => r.ExistsAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        await _sut.ChangeAssigneeAsync(1, 99);

        request.AssigneeId.Should().Be(99);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetFilteredAsync_maps_repository_items_to_dtos()
    {
        var filter = new RequestFilter(Status: RequestStatus.InProgress, AssigneeId: 5);
        var items = new List<RequestListItem>
        {
            new(1, "REQ-000001", DateTime.UtcNow, "Author", 5, "Assignee",
                "IT", "desc", DateOnly.FromDateTime(DateTime.UtcNow), RequestStatus.InProgress, IsOverdue: true)
        };
        _requestRepository
            .Setup(r => r.GetFilteredAsync(filter, 0, 50, It.IsAny<CancellationToken>()))
            .ReturnsAsync((items, 1));

        var (result, total) = await _sut.GetFilteredAsync(filter, page: 1, pageSize: 50);

        total.Should().Be(1);
        result.Should().ContainSingle(r => r.Number == "REQ-000001" && r.IsOverdue);
    }
    [Fact]
    public async Task ChangeStatusAsync_throws_when_trying_to_change_from_terminal_Done_status()
    {
        var request = new Request("REQ-000001", 1, 2, "desc", DateOnly.FromDateTime(DateTime.UtcNow));
        request.ChangeStatus(RequestStatus.InProgress);
        request.ChangeStatus(RequestStatus.Done);
        _requestRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(request);

        var act = () => _sut.ChangeStatusAsync(1, RequestStatus.InProgress);

        await act.Should().ThrowAsync<InvalidStatusTransitionException>();
    }

  

    [Fact]
    public async Task GetFilteredAsync_returns_empty_list_when_no_matches()
    {
        var filter = new RequestFilter(OnlyOverdue: true);
        _requestRepository
            .Setup(r => r.GetFilteredAsync(filter, 0, 50, It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<RequestListItem>(), 0));

        var (result, total) = await _sut.GetFilteredAsync(filter, page: 1, pageSize: 50);

        total.Should().Be(0);
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetFilteredAsync_calculates_correct_skip_for_page_three()
    {
        var filter = new RequestFilter();
        _requestRepository
            .Setup(r => r.GetFilteredAsync(filter, /* skip = */ 100, /* take = */ 50, It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<RequestListItem>(), 0));

        await _sut.GetFilteredAsync(filter, page: 3, pageSize: 50);

        _requestRepository.Verify(r => r.GetFilteredAsync(filter, 100, 50, It.IsAny<CancellationToken>()), Times.Once);
    }
}