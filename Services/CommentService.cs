using BarberApi.Dtos.Comments;
using BarberApi.Exceptions;
using BarberApi.Models;
using BarberApi.Repositories;

namespace BarberApi.Services;

public sealed class CommentService(ICommentRepository repository)
    : ICommentService
{
    private const int MaxPageSize = 100;

    public async Task<CommentResponse> CreateAsync(
        CreateCommentRequest request,
        CancellationToken cancellationToken)
    {
        if (!await repository.BranchExistsAsync(request.BranchId, cancellationToken))
        {
            throw new NotFoundException("Sucursal no encontrada.");
        }

        var comment = new Comment
        {
            Content = request.Content.Trim(),
            Rating = request.Rating,
            BranchId = request.BranchId
        };

        await repository.AddAsync(comment, cancellationToken);

        var (items, _) = await repository.GetPagedAsync(
            request.BranchId,
            1,
            1,
            cancellationToken);

        var created = items.FirstOrDefault(item => item.Id == comment.Id);
        if (created is null)
        {
            throw new NotFoundException("Comentario no encontrado.");
        }

        return Map(created);
    }

    public async Task<PagedCommentResponse> ListAsync(
        int branchId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        if (!await repository.BranchExistsAsync(branchId, cancellationToken))
        {
            throw new NotFoundException("Sucursal no encontrada.");
        }

        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var (items, totalCount) = await repository.GetPagedAsync(
            branchId,
            pageNumber,
            pageSize,
            cancellationToken);

        return new PagedCommentResponse(
            items.Select(Map).ToArray(),
            pageNumber,
            pageSize,
            totalCount);
    }

    private static CommentResponse Map(Comment comment)
    {
        return new CommentResponse(
            comment.Id,
            comment.Content,
            comment.Rating,
            comment.BranchId,
            comment.Branch.Address,
            comment.Branch.City);
    }
}
