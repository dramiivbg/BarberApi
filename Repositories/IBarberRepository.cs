using BarberApi.Models;

namespace BarberApi.Repositories;

public interface IBarberRepository
{
    Task<Barber?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<bool> UserExistsAsync(
        string userId,
        CancellationToken cancellationToken);

    Task<bool> BranchExistsAsync(
        int branchId,
        CancellationToken cancellationToken);

    Task<bool> AssignmentExistsAsync(
        string userId,
        int branchId,
        int? excludedBarberId,
        CancellationToken cancellationToken);

    Task<bool> HasReservationsAsync(
        int barberId,
        CancellationToken cancellationToken);

    Task<(IReadOnlyCollection<Barber> Items, int TotalCount)> GetPagedAsync(
        int? branchId,
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task AddAsync(
        Barber barber,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        Barber barber,
        CancellationToken cancellationToken);

    Task DeleteAsync(
        Barber barber,
        CancellationToken cancellationToken);
}
