using BarberApi.Dtos.Comments;
using BarberApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberApi.Controllers;

[ApiController]
[Route("api/comment")]
public sealed class CommentController(ICommentService commentService)
    : ControllerBase
{
    [Authorize]
    [HttpPost]
    [ProducesResponseType<CommentResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<CommentResponse>> Create(
        [FromBody] CreateCommentRequest request,
        CancellationToken cancellationToken)
    {
        var response = await commentService.CreateAsync(request, cancellationToken);
        return Created($"/api/comment/{response.Id}", response);
    }

    [AllowAnonymous]
    [HttpGet("branch/{branchId:int}")]
    [ProducesResponseType<PagedCommentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedCommentResponse>> List(
        int branchId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var response = await commentService.ListAsync(
            branchId,
            pageNumber,
            pageSize,
            cancellationToken);
        return Ok(response);
    }
}
