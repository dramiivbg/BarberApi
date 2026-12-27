using System.ComponentModel.DataAnnotations;
using BarberApi.Dtos.Branches;
using BarberApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberApi.Controllers;

[ApiController]
[Route("api/branch")]
[Authorize]
public sealed class BranchController(IBranchService branchService)
    : ControllerBase
{
    [HttpGet("nearby")]
    [AllowAnonymous]
    [ProducesResponseType<IReadOnlyCollection<NearbyBranchResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyCollection<NearbyBranchResponse>>> GetNearby(
        [FromQuery][Range(-90, 90)] double latitude,
        [FromQuery][Range(-180, 180)] double longitude,
        [FromQuery][Range(0.1, 500)] double radiusKm = 10,
        CancellationToken cancellationToken = default)
    {
        var response = await branchService.GetNearbyAsync(
            new NearbyBranchesRequest(latitude, longitude, radiusKm),
            cancellationToken);
        return Ok(response);
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin")]
    [ProducesResponseType<BranchResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<BranchResponse>> Create(
        [FromBody] CreateBranchRequest request,
        CancellationToken cancellationToken)
    {
        var response = await branchService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet]
    [ProducesResponseType<PagedBranchResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PagedBranchResponse>> List(
        [FromQuery][Range(1, int.MaxValue)] int barberShopId,
        [FromQuery] string? search,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var response = await branchService.ListAsync(
            barberShopId,
            search,
            pageNumber,
            pageSize,
            cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<BranchResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<BranchResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var response = await branchService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "SuperAdmin")]
    [ProducesResponseType<BranchResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<BranchResponse>> Update(
        int id,
        [FromBody] UpdateBranchRequest request,
        CancellationToken cancellationToken)
    {
        var response = await branchService.UpdateAsync(id, request, cancellationToken);
        return Ok(response);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "SuperAdmin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> SetStatus(
        int id,
        [FromBody] SetBranchStatusRequest request,
        CancellationToken cancellationToken)
    {
        await branchService.SetStatusAsync(id, request.IsActive, cancellationToken);
        return NoContent();
    }
}
