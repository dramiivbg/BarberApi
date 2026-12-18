using System.ComponentModel.DataAnnotations;

namespace BarberApi.Dtos.Comments;

public record CreateCommentRequest(
    [param: Required]
    [param: StringLength(1000, MinimumLength = 1)]
    string Content,

    [param: Required]
    [param: Range(1, 5)]
    double Rating,

    [param: Required]
    int BranchId);

public record CommentResponse(
    int Id,
    string Content,
    double Rating,
    int BranchId,
    string BranchAddress,
    string BranchCity);

public record PagedCommentResponse(
    IReadOnlyCollection<CommentResponse> Items,
    int PageNumber,
    int PageSize,
    int TotalCount);
