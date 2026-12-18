using BarberApi.Models;

namespace BarberApi.Repositories;

public interface ICommentRepository
{
    Task<bool> BranchExistsAsync(
        int branchId,
        CancellationToken cancellationToken);

    Task<(IReadOnlyCollection<Comment> Items, int TotalCount)> GetPagedAsync(
        int branchId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task AddAsync(
        Comment comment,
        CancellationToken cancellationToken);
}
