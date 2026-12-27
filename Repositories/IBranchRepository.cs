using BarberApi.Models;

namespace BarberApi.Repositories;

public interface IBranchRepository
{
    Task<Branches?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<bool> BarberShopExistsAsync(
        int barberShopId,
        CancellationToken cancellationToken);

    Task<(IReadOnlyCollection<Branches> Items, int TotalCount)> GetPagedAsync(
        int barberShopId,
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task AddAsync(
        Branches branch,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        Branches branch,
        CancellationToken cancellationToken);

    Task<IReadOnlyCollection<Branches>> GetActiveAsync(
        CancellationToken cancellationToken);
}
