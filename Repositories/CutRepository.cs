using BarberApi.Data;
using BarberApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberApi.Repositories;

public sealed class CutRepository(AppDbContext dbContext)
    : ICutRepository
{
    public async Task<Cut?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await dbContext.Cuts
            .Include(cut => cut.Branch)
            .FirstOrDefaultAsync(cut => cut.Id == id, cancellationToken);
    }

    public async Task<bool> BranchExistsAsync(
        int branchId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Branches
            .AsNoTracking()
            .AnyAsync(branch => branch.Id == branchId, cancellationToken);
    }

    public async Task<bool> ExistsInBranchAsync(
        string name,
        int branchId,
        int? excludedCutId,
        CancellationToken cancellationToken)
    {
        var normalizedName = name.Trim().ToLower();
        return await dbContext.Cuts
            .AsNoTracking()
            .AnyAsync(cut =>
                cut.BranchId == branchId
                && cut.Name.ToLower() == normalizedName
                && (!excludedCutId.HasValue || cut.Id != excludedCutId.Value),
                cancellationToken);
    }

    public async Task<bool> HasReservationsAsync(
        int cutId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Reservations
            .AsNoTracking()
            .AnyAsync(reservation => reservation.CutId == cutId, cancellationToken);
    }

    public async Task<(IReadOnlyCollection<Cut> Items, int TotalCount)> GetPagedAsync(
        int branchId,
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Cuts
            .AsNoTracking()
            .Include(cut => cut.Branch)
            .AsQueryable();

        query = query.Where(cut => cut.BranchId == branchId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(cut =>
                cut.Name.Contains(term)
                || cut.Description.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(cut => cut.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task AddAsync(
        Cut cut,
        CancellationToken cancellationToken)
    {
        dbContext.Cuts.Add(cut);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Cut cut,
        CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        Cut cut,
        CancellationToken cancellationToken)
    {
        dbContext.Cuts.Remove(cut);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
