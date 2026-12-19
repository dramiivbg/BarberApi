using BarberApi.Models;

namespace BarberApi.Repositories;

public interface IPlanRepository
{
    Task<Plan?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<(IReadOnlyCollection<Plan> Items, int TotalCount)> GetPagedAsync(
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);
}
