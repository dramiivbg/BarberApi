using BarberApi.Models;

namespace BarberApi.Repositories;

public interface IReservationRepository
{
    Task<Reservation?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<(IReadOnlyCollection<Reservation> Items, int TotalCount)> GetPagedAsync(
        int branchId,
        string? userId,
        string? assignedAdminId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task<bool> UserIsAssignedToBranchAsync(
        string userId,
        int branchId,
        CancellationToken cancellationToken);

    Task<bool> BranchExistsAndIsActiveAsync(
        int branchId,
        CancellationToken cancellationToken);

    Task<bool> CutBelongsToBranchAsync(
        int cutId,
        int branchId,
        CancellationToken cancellationToken);

    Task<bool> BarberBelongsToBranchAsync(
        int barberId,
        int branchId,
        CancellationToken cancellationToken);

    Task<WorksHour?> GetWorksHourAsync(
        int branchId,
        string dayOfWeek,
        CancellationToken cancellationToken);

    Task<bool> HasConflictAsync(
        int barberId,
        DateTime reservationDate,
        int? excludedReservationId,
        CancellationToken cancellationToken);

    Task AddAsync(
        Reservation reservation,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        Reservation reservation,
        CancellationToken cancellationToken);
}
