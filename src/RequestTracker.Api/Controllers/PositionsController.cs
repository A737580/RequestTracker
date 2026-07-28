using Microsoft.AspNetCore.Mvc;
using RequestTracker.Application.Abstractions;
using RequestTracker.Application.Employees.Dtos;

namespace RequestTracker.Api.Controllers;

[ApiController]
[Route("api/positions")]
public class PositionsController : ControllerBase
{
    private readonly IPositionRepository _positionRepository;

    public PositionsController(IPositionRepository positionRepository) =>
        _positionRepository = positionRepository;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PositionDto>>> GetAll(CancellationToken ct)
    {
        var positions = await _positionRepository.GetAllAsync(ct);
        return Ok(positions);
    }
}