using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using BarberApi.Dtos.Reservations;
using BarberApi.Exceptions;
using BarberApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberApi.Controllers;

[ApiController]
[Route("api/reservation")]
[Authorize]
public sealed class ReservationController(IReservationService reservationService)
    : ControllerBase
{
    [HttpPost("~/api/reservation")]
    [ProducesResponseType<ReservationResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ReservationResponse>> Create(
        [FromBody] CreateReservationRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var response = await reservationService.CreateAsync(userId, request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet]
    [ProducesResponseType<PagedReservationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PagedReservationResponse>> List(
        [FromQuery][Range(1, int.MaxValue)] int branchId,
        [FromQuery] string? filterUserId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var userId = GetUserId();
        var response = await reservationService.ListAsync(
            userId,
            User.IsInRole("SuperAdmin"),
            User.IsInRole("Admin"),
            branchId,
            filterUserId,
            pageNumber,
            pageSize,
            cancellationToken);
        return Ok(response);
    }

    [HttpGet("~/api/reservation/{id:int}")]
    [ProducesResponseType<ReservationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ReservationResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var response = await reservationService.GetByIdAsync(
            id,
            userId,
            User.IsInRole("SuperAdmin"),
            User.IsInRole("Admin"),
            cancellationToken);
        return Ok(response);
    }

    [HttpPut("~/api/reservation/{id:int}")]
    [ProducesResponseType<ReservationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReservationResponse>> Update(
        int id,
        [FromBody] UpdateReservationRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var response = await reservationService.UpdateAsync(
            id,
            userId,
            User.IsInRole("SuperAdmin"),
            User.IsInRole("Admin"),
            request,
            cancellationToken);
        return Ok(response);
    }

    [HttpPost("~/api/reservation/{id:int}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(
        int id,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        await reservationService.CancelAsync(
            id,
            userId,
            User.IsInRole("SuperAdmin"),
            User.IsInRole("Admin"),
            cancellationToken);
        return NoContent();
    }

    [HttpPost("~/api/reservation/{id:int}/confirm")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ProducesResponseType<ReservationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReservationResponse>> Confirm(
        int id,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var response = await reservationService.ConfirmAsync(
            id,
            userId,
            User.IsInRole("SuperAdmin"),
            cancellationToken);
        return Ok(response);
    }

    [HttpPost("~/api/reservation/{id:int}/complete")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ProducesResponseType<ReservationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReservationResponse>> Complete(
        int id,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var response = await reservationService.CompleteAsync(
            id,
            userId,
            User.IsInRole("SuperAdmin"),
            cancellationToken);
        return Ok(response);
    }

    private string GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedException("Usuario no autenticado.");
        }

        return userId;
    }
}
