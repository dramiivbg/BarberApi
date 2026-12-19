using BarberApi.Models;

namespace BarberApi.Repositories;

public interface IWorksHourRepository
{
    Task<WorksHour?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<bool> BranchExistsAsync(
        int branchId,
        CancellationToken cancellationToken);

    Task<bool> DayExistsAsync(
        int branchId,
        string dayOfWeek,
        int? excludedWorksHourId,
        CancellationToken cancellationToken);

    Task<(IReadOnlyCollection<WorksHour> Items, int TotalCount)> GetPagedAsync(
        int branchId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task AddAsync(
        WorksHour worksHour,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        WorksHour worksHour,
        CancellationToken cancellationToken);

    Task DeleteAsync(
        WorksHour worksHour,
        CancellationToken cancellationToken);
}
