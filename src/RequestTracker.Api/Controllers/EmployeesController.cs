using Microsoft.AspNetCore.Mvc;
using RequestTracker.Api.Contracts.Employees;
using RequestTracker.Application.Employees;
using RequestTracker.Application.Employees.Dtos;

namespace RequestTracker.Api.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController(IEmployeeService employeeService) => _employeeService = employeeService;

    [HttpPost]
    public async Task<ActionResult<EmployeeDto>> Create(CreateEmployeeRequest request, CancellationToken ct)
    {
        var dto = new CreateEmployeeDto(request.FullName, request.DepartmentId, request.PositionId);
        var result = await _employeeService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetList), new { }, result);
    }

    [HttpGet]
    public async Task<ActionResult<object>> GetList(
        [FromQuery] int? departmentId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
    {
        var (items, total) = await _employeeService.GetAllAsync(departmentId, page, pageSize, ct);
        return Ok(new { items, total, page, pageSize });
    }
}