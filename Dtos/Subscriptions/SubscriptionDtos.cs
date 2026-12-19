using System.ComponentModel.DataAnnotations;

namespace BarberApi.Dtos.Subscriptions;

public record CreateSubscriptionRequest(
    [param: Required]
    [param: Range(1, int.MaxValue)]
    int BarberShopId,

    [param: Required]
    [param: Range(1, int.MaxValue)]
    int PlanId,

    [param: Required]
    DateTime StartDate,

    [param: Required]
    DateTime EndDate);

public record UpdateSubscriptionRequest(
    [param: Required]
    [param: Range(1, int.MaxValue)]
    int PlanId,

    [param: Required]
    DateTime StartDate,

    [param: Required]
    DateTime EndDate);

public record SetSubscriptionStatusRequest(
    [param: Required]
    bool IsActive);

public record SubscriptionResponse(
    int Id,
    int BarberShopId,
    string BarberShopName,
    int PlanId,
    string PlanName,
    decimal PlanPrice,
    DateTime StartDate,
    DateTime EndDate,
    bool IsActive);

public record PagedSubscriptionResponse(
    IReadOnlyCollection<SubscriptionResponse> Items,
    int PageNumber,
    int PageSize,
    int TotalCount);
