// Controllers/DepartmentsController.cs
using Microsoft.AspNetCore.Mvc;
using RequestTracker.Application.Abstractions;
using RequestTracker.Application.Employees.Dtos;

namespace RequestTracker.Api.Controllers;

[ApiController]
[Route("api/departments")]
public class DepartmentsController : ControllerBase
{
    private readonly IDepartmentRepository _departmentRepository;

    public DepartmentsController(IDepartmentRepository departmentRepository) =>
        _departmentRepository = departmentRepository;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DepartmentDto>>> GetAll(CancellationToken ct)
    {
        var departments = await _departmentRepository.GetAllAsync(ct);
        return Ok(departments);
    }
}