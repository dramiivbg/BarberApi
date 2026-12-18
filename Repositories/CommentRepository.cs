using BarberApi.Data;
using BarberApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberApi.Repositories;

public sealed class CommentRepository(AppDbContext dbContext)
    : ICommentRepository
{
    public async Task<bool> BranchExistsAsync(
        int branchId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Branches
            .AsNoTracking()
            .AnyAsync(branch => branch.Id == branchId, cancellationToken);
    }

    public async Task<(IReadOnlyCollection<Comment> Items, int TotalCount)> GetPagedAsync(
        int branchId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Comments
            .AsNoTracking()
            .Include(comment => comment.Branch)
            .AsQueryable();

        query = query.Where(comment => comment.BranchId == branchId);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(comment => comment.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task AddAsync(
        Comment comment,
        CancellationToken cancellationToken)
    {
        dbContext.Comments.Add(comment);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
