using BarberApi.Models;

namespace BarberApi.Repositories;

public interface IGovernmentRepository
{
    Task<Governments?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<bool> AdminExistsAsync(
        string adminId,
        CancellationToken cancellationToken);

    Task<bool> BranchExistsAsync(
        int branchId,
        CancellationToken cancellationToken);

    Task<bool> AssignmentExistsAsync(
        string adminId,
        int branchId,
        int? excludedId,
        CancellationToken cancellationToken);

    Task<(IReadOnlyCollection<Governments> Items, int TotalCount)> GetPagedAsync(
        string adminId,
        int? branchId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task AddAsync(
        Governments government,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        Governments government,
        CancellationToken cancellationToken);

    Task DeleteAsync(
        Governments government,
        CancellationToken cancellationToken);
}
