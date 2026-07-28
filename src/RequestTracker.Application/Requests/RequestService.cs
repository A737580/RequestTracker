using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using RequestTracker.Application.Abstractions;
using RequestTracker.Application.Common.Exceptions;
using RequestTracker.Application.Requests.Dtos;
using RequestTracker.Domain.Employees;
using RequestTracker.Domain.Requests;

namespace RequestTracker.Application.Requests;

public class RequestService : IRequestService
{
    private readonly IRequestRepository _requestRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RequestService(
        IRequestRepository requestRepository,
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork)
    {
        _requestRepository = requestRepository;
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<RequestDto> CreateAsync(CreateRequestDto dto, CancellationToken ct = default)
    {
        if (!await _employeeRepository.ExistsAsync(dto.AuthorId, ct))
            throw new NotFoundException(nameof(Employee), dto.AuthorId);

        if (!await _employeeRepository.ExistsAsync(dto.AssigneeId, ct))
            throw new NotFoundException(nameof(Employee), dto.AssigneeId);

        // Number присваивается временным значением — реальный номер зависит от Id,
        // который EF выдаст только после первого SaveChanges (см. ниже).
        var request = new Request(
            number: "TEMP",
            authorId: dto.AuthorId,
            assigneeId: dto.AssigneeId,
            description: dto.Description,
            dueDate: dto.DueDate);

        await _requestRepository.AddAsync(request, ct);
        await _unitOfWork.SaveChangesAsync(ct); // тут Request.Id становится известен

        request.AssignNumber($"REQ-{request.Id:D6}");
        await _unitOfWork.SaveChangesAsync(ct);

        var assignee = await _employeeRepository.GetSummaryAsync(dto.AssigneeId, ct);
        var author = await _employeeRepository.GetSummaryAsync(dto.AuthorId, ct);

        return MapToDto(request, author!.FullName, assignee!.FullName, assignee.DepartmentName);
    }

    public async Task ChangeStatusAsync(long requestId, RequestStatus newStatus, CancellationToken ct = default)
    {
        var request = await _requestRepository.GetByIdAsync(requestId, ct)
            ?? throw new NotFoundException(nameof(Request), requestId);

        request.ChangeStatus(newStatus); // бросит InvalidStatusTransitionException при недопустимом переходе

        await _unitOfWork.SaveChangesAsync(ct);
    }

    public async Task ChangeAssigneeAsync(long requestId, int newAssigneeId, CancellationToken ct = default)
    {
        var request = await _requestRepository.GetByIdAsync(requestId, ct)
            ?? throw new NotFoundException(nameof(Request), requestId);

        if (!await _employeeRepository.ExistsAsync(newAssigneeId, ct))
            throw new NotFoundException(nameof(Employee), newAssigneeId);

        request.ReassignTo(newAssigneeId);

        await _unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<(IReadOnlyList<RequestDto> Items, int TotalCount)> GetFilteredAsync(
        RequestFilter filter, int page, int pageSize, CancellationToken ct = default)
    {
        var skip = (page - 1) * pageSize;
        var (items, total) = await _requestRepository.GetFilteredAsync(filter, skip, pageSize, ct);

        var dtos = items.Select(i => new RequestDto(
            i.Id, i.Number, i.CreatedDate, i.AuthorName, i.AssigneeId,
            i.AssigneeName, i.DepartmentName, i.Description, i.DueDate, i.Status, i.IsOverdue))
            .ToList();

        return (dtos, total);
    }

    private static RequestDto MapToDto(Request r, string authorName, string assigneeName, string departmentName) =>
        new(r.Id, r.Number, r.CreatedDate, authorName, r.AssigneeId, assigneeName,
            departmentName, r.Description, r.DueDate, r.Status, r.IsOverdue(DateOnly.FromDateTime(DateTime.UtcNow)));
}