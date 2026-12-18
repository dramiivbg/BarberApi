using BarberApi.Data;
using BarberApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberApi.Repositories;

public sealed class GovernmentRepository(AppDbContext dbContext)
    : IGovernmentRepository
{
    public async Task<Governments?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await dbContext.Governments
            .Include(government => government.Admin)
            .Include(government => government.Branch)
            .FirstOrDefaultAsync(government => government.Id == id, cancellationToken);
    }

    public async Task<bool> AdminExistsAsync(
        string adminId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .AsNoTracking()
            .AnyAsync(user => user.Id == adminId, cancellationToken);
    }

    public async Task<bool> BranchExistsAsync(
        int branchId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Branches
            .AsNoTracking()
            .AnyAsync(branch => branch.Id == branchId, cancellationToken);
    }

    public async Task<bool> AssignmentExistsAsync(
        string adminId,
        int branchId,
        int? excludedId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Governments
            .AsNoTracking()
            .AnyAsync(government =>
                government.AdminId == adminId
                && government.BranchId == branchId
                && (!excludedId.HasValue || government.Id != excludedId.Value),
                cancellationToken);
    }

    public async Task<(IReadOnlyCollection<Governments> Items, int TotalCount)> GetPagedAsync(
        string adminId,
        int? branchId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Governments
            .AsNoTracking()
            .Include(government => government.Admin)
            .Include(government => government.Branch)
            .AsQueryable();

        query = query.Where(government => government.AdminId == adminId);
        if (branchId.HasValue)
        {
            query = query.Where(government => government.BranchId == branchId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(government => government.Admin.Email)
            .ThenBy(government => government.Branch.City)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task AddAsync(
        Governments government,
        CancellationToken cancellationToken)
    {
        dbContext.Governments.Add(government);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Governments government,
        CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        Governments government,
        CancellationToken cancellationToken)
    {
        dbContext.Governments.Remove(government);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
