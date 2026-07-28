using Microsoft.AspNetCore.Mvc;
using RequestTracker.Api.Contracts.Requests;
using RequestTracker.Application.Requests;
using RequestTracker.Application.Requests.Dtos;
using RequestTracker.Domain.Requests;

namespace RequestTracker.Api.Controllers;

[ApiController]
[Route("api/requests")]
public class RequestsController : ControllerBase
{
    private readonly IRequestService _requestService;

    public RequestsController(IRequestService requestService) => _requestService = requestService;

    [HttpPost]
    public async Task<ActionResult<RequestDto>> Create(CreateRequestRequest request, CancellationToken ct)
    {
        var dto = new CreateRequestDto(request.AuthorId, request.AssigneeId, request.Description, request.DueDate);
        var result = await _requestService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetList), new { }, result);
    }

    [HttpPatch("{id:long}/status")]
    public async Task<IActionResult> ChangeStatus(long id, ChangeStatusRequest request, CancellationToken ct)
    {
        await _requestService.ChangeStatusAsync(id, request.NewStatus, ct);
        return NoContent();
    }

    [HttpPatch("{id:long}/assignee")]
    public async Task<IActionResult> ChangeAssignee(long id, ChangeAssigneeRequest request, CancellationToken ct)
    {
        await _requestService.ChangeAssigneeAsync(id, request.NewAssigneeId, ct);
        return NoContent();
    }

    [HttpGet]
    public async Task<ActionResult<object>> GetList(
        [FromQuery] RequestStatus? status,
        [FromQuery] int? assigneeId,
        [FromQuery] int? departmentId,
        [FromQuery] bool onlyOverdue = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
    {
        var filter = new RequestFilter(status, assigneeId, departmentId, onlyOverdue);
        var (items, total) = await _requestService.GetFilteredAsync(filter, page, pageSize, ct);
        return Ok(new { items, total, page, pageSize });
    }
}