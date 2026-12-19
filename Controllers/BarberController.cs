using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using BarberApi.Dtos.Barbers;
using BarberApi.Exceptions;
using BarberApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberApi.Controllers;

[ApiController]
[Route("api/barber")]
[Authorize]
public sealed class BarberController(IBarberService barberService)
    : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ProducesResponseType<BarberResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BarberResponse>> Create(
        [FromBody] CreateBarberRequest request,
        CancellationToken cancellationToken)
    {
        var response = await barberService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ProducesResponseType<PagedBarberResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedBarberResponse>> List(
        [FromQuery][Range(1, int.MaxValue)] int branchId,
        [FromQuery] string? search,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var response = await barberService.ListAsync(
            branchId,
            search,
            pageNumber,
            pageSize,
            cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<BarberResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<BarberResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var authenticatedUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(authenticatedUserId))
        {
            throw new UnauthorizedException("Usuario no autenticado.");
        }

        var response = await barberService.GetByIdAsync(
            id,
            authenticatedUserId,
            User.IsInRole("Admin"),
            User.IsInRole("SuperAdmin"),
            cancellationToken);
        return Ok(response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ProducesResponseType<BarberResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BarberResponse>> Update(
        int id,
        [FromBody] UpdateBarberRequest request,
        CancellationToken cancellationToken)
    {
        var response = await barberService.UpdateAsync(id, request, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await barberService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
