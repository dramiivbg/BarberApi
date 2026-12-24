using System.Security.Claims;
using BarberApi.Dtos.BarberShops;
using BarberApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberApi.Controllers;

[ApiController]
[Route("api/barbershop")]
[Authorize]
public sealed class BarberShopController(IBarberShopService barberShopService)
    : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "SuperAdmin")]
    [ProducesResponseType<BarberShopResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<BarberShopResponse>> Create(
        [FromBody] CreateBarberShopRequest request,
        CancellationToken cancellationToken)
    {
        var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(ownerId))
        {
            return Unauthorized();
        }

        var response = await barberShopService.CreateAsync(
            request,
            ownerId,
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet]
    [ProducesResponseType<PagedBarberShopResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PagedBarberShopResponse>> List(
        [FromQuery] string? search,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var response = await barberShopService.ListAsync(
            search,
            pageNumber,
            pageSize,
            cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<BarberShopResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<BarberShopResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var response = await barberShopService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "SuperAdmin")]
    [ProducesResponseType<BarberShopResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<BarberShopResponse>> Update(
        int id,
        [FromBody] UpdateBarberShopRequest request,
        CancellationToken cancellationToken)
    {
        var response = await barberShopService.UpdateAsync(
            id,
            request,
            cancellationToken);
        return Ok(response);
    }
}
