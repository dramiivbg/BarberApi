using BarberApi.Models;

namespace BarberApi.Repositories;

public interface ISubscriptionRepository
{
    Task<Subscription?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<bool> BarberShopExistsAsync(
        int barberShopId,
        CancellationToken cancellationToken);

    Task<bool> PlanExistsAsync(
        int planId,
        CancellationToken cancellationToken);

    Task<bool> BarberShopHasActiveSubscriptionAsync(
        int barberShopId,
        int? excludedSubscriptionId,
        CancellationToken cancellationToken);

    Task<(IReadOnlyCollection<Subscription> Items, int TotalCount)> GetPagedAsync(
        int barberShopId,
        string? ownerId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task AddAsync(
        Subscription subscription,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        Subscription subscription,
        CancellationToken cancellationToken);
}
