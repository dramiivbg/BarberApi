using BarberApi.Data;
using BarberApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberApi.Repositories;

public sealed class BranchRepository(AppDbContext dbContext)
    : IBranchRepository
{
    public async Task<Branches?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await dbContext.Branches
            .Include(branch => branch.BarberShop)
            .FirstOrDefaultAsync(branch => branch.Id == id, cancellationToken);
    }

    public async Task<bool> BarberShopExistsAsync(
        int barberShopId,
        CancellationToken cancellationToken)
    {
        return await dbContext.BarberShops
            .AsNoTracking()
            .AnyAsync(shop => shop.Id == barberShopId, cancellationToken);
    }

    public async Task<(IReadOnlyCollection<Branches> Items, int TotalCount)> GetPagedAsync(
        int barberShopId,
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Branches
            .AsNoTracking()
            .Include(branch => branch.BarberShop)
            .AsQueryable();

        query = query.Where(branch => branch.BarberShopId == barberShopId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(branch =>
                branch.Address.Contains(term)
                || branch.City.Contains(term)
                || branch.PhoneNumber.Contains(term)
                || branch.BarberShop.Name.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(branch => branch.City)
            .ThenBy(branch => branch.Address)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task AddAsync(
        Branches branch,
        CancellationToken cancellationToken)
    {
        dbContext.Branches.Add(branch);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Branches branch,
        CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Branches>> GetActiveAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.Branches
            .AsNoTracking()
            .Include(branch => branch.BarberShop)
            .Where(branch => branch.IsActive)
            .OrderBy(branch => branch.City)
            .ThenBy(branch => branch.Address)
            .ToListAsync(cancellationToken);
    }
}
