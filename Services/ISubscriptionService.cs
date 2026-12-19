using BarberApi.Dtos.Subscriptions;

namespace BarberApi.Services;

public interface ISubscriptionService
{
    Task<SubscriptionResponse> CreateAsync(
        CreateSubscriptionRequest request,
        CancellationToken cancellationToken);

    Task<PagedSubscriptionResponse> ListAsync(
        int barberShopId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task<SubscriptionResponse> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<SubscriptionResponse> UpdateAsync(
        int id,
        UpdateSubscriptionRequest request,
        CancellationToken cancellationToken);

    Task SetStatusAsync(
        int id,
        bool isActive,
        CancellationToken cancellationToken);
}
