using BarberApi.Dtos.Governments;
using BarberApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberApi.Controllers;

[ApiController]
[Route("api/government")]
[Authorize(Roles = "Admin,SuperAdmin")]
public sealed class GovernmentController(IGovernmentService governmentService)
    : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<GovernmentResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<GovernmentResponse>> Create(
        [FromBody] CreateGovernmentRequest request,
        CancellationToken cancellationToken)
    {
        var response = await governmentService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet("admin/{adminId}")]
    [ProducesResponseType<PagedGovernmentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PagedGovernmentResponse>> List(
        string adminId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var response = await governmentService.ListAsync(
            adminId,
            pageNumber,
            pageSize,
            cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<GovernmentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GovernmentResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var response = await governmentService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "SuperAdmin")]
    [ProducesResponseType<GovernmentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<GovernmentResponse>> Update(
        int id,
        [FromBody] UpdateGovernmentRequest request,
        CancellationToken cancellationToken)
    {
        var response = await governmentService.UpdateAsync(
            id,
            request,
            cancellationToken);
        return Ok(response);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "SuperAdmin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await governmentService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
