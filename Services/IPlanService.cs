using BarberApi.Dtos.Plans;

namespace BarberApi.Services;

public interface IPlanService
{
    Task<PagedPlanResponse> ListAsync(
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task<PlanResponse> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);
}
