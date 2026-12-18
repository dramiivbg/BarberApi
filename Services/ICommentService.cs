using BarberApi.Dtos.Comments;

namespace BarberApi.Services;

public interface ICommentService
{
    Task<CommentResponse> CreateAsync(
        CreateCommentRequest request,
        CancellationToken cancellationToken);

    Task<PagedCommentResponse> ListAsync(
        int branchId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);
}
