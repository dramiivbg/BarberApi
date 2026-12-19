using BarberApi.Data;
using BarberApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberApi.Repositories;

public sealed class SubscriptionRepository(AppDbContext dbContext)
    : ISubscriptionRepository
{
    public async Task<Subscription?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await dbContext.Subscriptions
            .Include(subscription => subscription.BarberShop)
            .Include(subscription => subscription.Plan)
            .FirstOrDefaultAsync(subscription => subscription.Id == id, cancellationToken);
    }

    public async Task<bool> BarberShopExistsAsync(
        int barberShopId,
        CancellationToken cancellationToken)
    {
        return await dbContext.BarberShops
            .AsNoTracking()
            .AnyAsync(shop => shop.Id == barberShopId, cancellationToken);
    }

    public async Task<bool> PlanExistsAsync(
        int planId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Plans
            .AsNoTracking()
            .AnyAsync(plan => plan.Id == planId, cancellationToken);
    }

    public async Task<bool> BarberShopHasActiveSubscriptionAsync(
        int barberShopId,
        int? excludedSubscriptionId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Subscriptions
            .AsNoTracking()
            .AnyAsync(subscription =>
                subscription.BarberShopId == barberShopId
                && subscription.IsActive
                && (!excludedSubscriptionId.HasValue || subscription.Id != excludedSubscriptionId.Value),
                cancellationToken);
    }

    public async Task<(IReadOnlyCollection<Subscription> Items, int TotalCount)> GetPagedAsync(
        int barberShopId,
        string? ownerId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Subscriptions
            .AsNoTracking()
            .Include(subscription => subscription.BarberShop)
            .Include(subscription => subscription.Plan)
            .AsQueryable();

        query = query.Where(subscription =>
            subscription.BarberShopId == barberShopId);
        if (!string.IsNullOrWhiteSpace(ownerId))
        {
            query = query.Where(subscription =>
                subscription.BarberShop.OwnerId == ownerId);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(subscription => subscription.StartDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task AddAsync(
        Subscription subscription,
        CancellationToken cancellationToken)
    {
        dbContext.Subscriptions.Add(subscription);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Subscription subscription,
        CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
