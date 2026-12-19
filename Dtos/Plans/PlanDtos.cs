namespace BarberApi.Dtos.Plans;

public record PlanResponse(
    int Id,
    string Name,
    string Description,
    decimal Price);

public record PagedPlanResponse(
    IReadOnlyCollection<PlanResponse> Items,
    int PageNumber,
    int PageSize,
    int TotalCount);
