using BarberApi.Dtos.Plans;
using BarberApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BarberApi.Controllers;

[ApiController]
[Route("api/plan")]
public sealed class PlanController(IPlanService planService)
    : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedPlanResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedPlanResponse>> List(
        [FromQuery] string? search,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var response = await planService.ListAsync(
            search,
            pageNumber,
            pageSize,
            cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<PlanResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PlanResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var response = await planService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }
}
