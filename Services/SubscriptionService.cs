using BarberApi.Dtos.Subscriptions;
using BarberApi.Exceptions;
using BarberApi.Models;
using BarberApi.Repositories;

namespace BarberApi.Services;

public sealed class SubscriptionService(ISubscriptionRepository repository)
    : ISubscriptionService
{
    private const int MaxPageSize = 100;

    public async Task<SubscriptionResponse> CreateAsync(
        CreateSubscriptionRequest request,
        CancellationToken cancellationToken)
    {
        await EnsureReferencesAsync(
            request.BarberShopId,
            request.PlanId,
            cancellationToken);
        ValidateDates(request.StartDate, request.EndDate);

        if (await repository.BarberShopHasActiveSubscriptionAsync(
            request.BarberShopId,
            null,
            cancellationToken))
        {
            throw new ConflictException(
                "La barbería ya tiene una suscripción activa.");
        }

        var subscription = new Subscription
        {
            BarberShopId = request.BarberShopId,
            PlanId = request.PlanId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            IsActive = request.EndDate >= DateTime.UtcNow
        };

        await repository.AddAsync(subscription, cancellationToken);
        var created = await repository.GetByIdAsync(subscription.Id, cancellationToken);
        return Map(created!);
    }

    public async Task<PagedSubscriptionResponse> ListAsync(
        int barberShopId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        await EnsureReferencesAsync(barberShopId, null, cancellationToken);

        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var (items, totalCount) = await repository.GetPagedAsync(
            barberShopId,
            null,
            pageNumber,
            pageSize,
            cancellationToken);

        return new PagedSubscriptionResponse(
            items.Select(Map).ToArray(),
            pageNumber,
            pageSize,
            totalCount);
    }

    public async Task<SubscriptionResponse> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var subscription = await repository.GetByIdAsync(id, cancellationToken);
        if (subscription is null)
        {
            throw new NotFoundException("Suscripción no encontrada.");
        }

        return Map(subscription);
    }

    public async Task<SubscriptionResponse> UpdateAsync(
        int id,
        UpdateSubscriptionRequest request,
        CancellationToken cancellationToken)
    {
        var subscription = await repository.GetByIdAsync(id, cancellationToken);
        if (subscription is null)
        {
            throw new NotFoundException("Suscripción no encontrada.");
        }

        await EnsureReferencesAsync(subscription.BarberShopId, request.PlanId, cancellationToken);
        ValidateDates(request.StartDate, request.EndDate);

        subscription.PlanId = request.PlanId;
        subscription.StartDate = request.StartDate;
        subscription.EndDate = request.EndDate;

        if (subscription.IsActive)
        {
            subscription.IsActive = request.EndDate >= DateTime.UtcNow;
        }

        await repository.UpdateAsync(subscription, cancellationToken);
        var updated = await repository.GetByIdAsync(id, cancellationToken);
        return Map(updated!);
    }

    public async Task SetStatusAsync(
        int id,
        bool isActive,
        CancellationToken cancellationToken)
    {
        var subscription = await repository.GetByIdAsync(id, cancellationToken);
        if (subscription is null)
        {
            throw new NotFoundException("Suscripción no encontrada.");
        }

        if (isActive)
        {
            if (subscription.EndDate < DateTime.UtcNow)
            {
                throw new ConflictException(
                    "No se puede activar una suscripción vencida.");
            }
            if (await repository.BarberShopHasActiveSubscriptionAsync(
                subscription.BarberShopId,
                id,
                cancellationToken))
            {
                throw new ConflictException(
                    "La barbería ya tiene otra suscripción activa.");
            }
        }

        subscription.IsActive = isActive;
        await repository.UpdateAsync(subscription, cancellationToken);
    }

    private async Task EnsureReferencesAsync(
        int barberShopId,
        int? planId,
        CancellationToken cancellationToken)
    {
        if (!await repository.BarberShopExistsAsync(barberShopId, cancellationToken))
        {
            throw new NotFoundException("Barbería no encontrada.");
        }
        if (planId.HasValue
            && !await repository.PlanExistsAsync(planId.Value, cancellationToken))
        {
            throw new NotFoundException("Plan no encontrado.");
        }
    }

    private static void ValidateDates(DateTime startDate, DateTime endDate)
    {
        if (endDate <= startDate)
        {
            throw new BadRequestException(
                "La fecha de fin debe ser posterior a la fecha de inicio.");
        }
    }

    private static SubscriptionResponse Map(Subscription subscription)
    {
        return new SubscriptionResponse(
            subscription.Id,
            subscription.BarberShopId,
            subscription.BarberShop.Name,
            subscription.PlanId,
            subscription.Plan.Name,
            subscription.Plan.Price,
            subscription.StartDate,
            subscription.EndDate,
            subscription.IsActive);
    }
}
