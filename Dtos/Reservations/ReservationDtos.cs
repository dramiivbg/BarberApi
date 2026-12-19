using System.ComponentModel.DataAnnotations;

namespace BarberApi.Dtos.Reservations;

public record CreateReservationRequest(
    [param: Required]
    [param: Range(1, int.MaxValue)]
    int BarberId,

    [param: Required]
    [param: Range(1, int.MaxValue)]
    int CutId,

    [param: Required]
    [param: Range(1, int.MaxValue)]
    int BranchId,

    [param: Required]
    DateTime ReservationDate);

public record UpdateReservationRequest(
    [param: Required]
    [param: Range(1, int.MaxValue)]
    int BarberId,

    [param: Required]
    [param: Range(1, int.MaxValue)]
    int CutId,

    [param: Required]
    [param: Range(1, int.MaxValue)]
    int BranchId,

    [param: Required]
    DateTime ReservationDate);

public record ReservationResponse(
    int Id,
    int BarberId,
    int CutId,
    string CutName,
    int BranchId,
    string BranchAddress,
    string BranchCity,
    string UserId,
    bool IsConfirmed,
    bool IsCompleted,
    bool IsCancelled,
    DateTime ReservationDate);

public record PagedReservationResponse(
    IReadOnlyCollection<ReservationResponse> Items,
    int PageNumber,
    int PageSize,
    int TotalCount);
