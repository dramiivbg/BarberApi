using BarberApi.Dtos.Plans;
using BarberApi.Exceptions;
using BarberApi.Models;
using BarberApi.Repositories;

namespace BarberApi.Services;

public sealed class PlanService(IPlanRepository repository)
    : IPlanService
{
    private const int MaxPageSize = 100;

    public async Task<PagedPlanResponse> ListAsync(
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var (items, totalCount) = await repository.GetPagedAsync(
            search,
            pageNumber,
            pageSize,
            cancellationToken);

        return new PagedPlanResponse(
            items.Select(Map).ToArray(),
            pageNumber,
            pageSize,
            totalCount);
    }

    public async Task<PlanResponse> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var plan = await repository.GetByIdAsync(id, cancellationToken);
        if (plan is null)
        {
            throw new NotFoundException("Plan no encontrado.");
        }

        return Map(plan);
    }

    private static PlanResponse Map(Plan plan)
    {
        return new PlanResponse(
            plan.Id,
            plan.Name,
            plan.Description,
            plan.Price);
    }
}
