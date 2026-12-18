using BarberApi.Models;

namespace BarberApi.Repositories;

public interface ICutRepository
{
    Task<Cut?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<bool> BranchExistsAsync(
        int branchId,
        CancellationToken cancellationToken);

    Task<bool> ExistsInBranchAsync(
        string name,
        int branchId,
        int? excludedCutId,
        CancellationToken cancellationToken);

    Task<bool> HasReservationsAsync(
        int cutId,
        CancellationToken cancellationToken);

    Task<(IReadOnlyCollection<Cut> Items, int TotalCount)> GetPagedAsync(
        int branchId,
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task AddAsync(
        Cut cut,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        Cut cut,
        CancellationToken cancellationToken);

    Task DeleteAsync(
        Cut cut,
        CancellationToken cancellationToken);
}
