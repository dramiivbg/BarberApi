using BarberApi.Dtos.Reservations;

namespace BarberApi.Services;

public interface IReservationService
{
    Task<ReservationResponse> CreateAsync(
        string userId,
        CreateReservationRequest request,
        CancellationToken cancellationToken);

    Task<PagedReservationResponse> ListAsync(
        string userId,
        bool isSuperAdmin,
        bool isAdmin,
        int? branchId,
        string? filterUserId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task<ReservationResponse> GetByIdAsync(
        int id,
        string userId,
        bool isSuperAdmin,
        bool isAdmin,
        CancellationToken cancellationToken);

    Task<ReservationResponse> UpdateAsync(
        int id,
        string userId,
        bool isSuperAdmin,
        bool isAdmin,
        UpdateReservationRequest request,
        CancellationToken cancellationToken);

    Task CancelAsync(
        int id,
        string userId,
        bool isSuperAdmin,
        bool isAdmin,
        CancellationToken cancellationToken);

    Task<ReservationResponse> ConfirmAsync(
        int id,
        string userId,
        bool isSuperAdmin,
        CancellationToken cancellationToken);

    Task<ReservationResponse> CompleteAsync(
        int id,
        string userId,
        bool isSuperAdmin,
        CancellationToken cancellationToken);
}
