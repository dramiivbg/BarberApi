using BarberApi.Data;
using BarberApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberApi.Repositories;

public sealed class BarberShopRepository(AppDbContext dbContext)
    : IBarberShopRepository
{
    public async Task<BarberShop?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await dbContext.BarberShops
            .Include(shop => shop.Owner)
            .FirstOrDefaultAsync(shop => shop.Id == id, cancellationToken);
    }

    public async Task<BarberShop?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken)
    {
        return await dbContext.BarberShops
            .AsNoTracking()
            .FirstOrDefaultAsync(
                shop => shop.Email == email,
                cancellationToken);
    }

    public async Task<(IReadOnlyCollection<BarberShop> Items, int TotalCount)> GetPagedAsync(
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = dbContext.BarberShops
            .AsNoTracking()
            .Include(shop => shop.Owner)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(shop =>
                shop.Name.Contains(term)
                || shop.Email.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(shop => shop.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task AddAsync(
        BarberShop barberShop,
        CancellationToken cancellationToken)
    {
        dbContext.BarberShops.Add(barberShop);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        BarberShop barberShop,
        CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
