using System.ComponentModel.DataAnnotations;

namespace BarberApi.Dtos.Barbers;

public record CreateBarberRequest(
    [param: Required]
    [param: StringLength(450, MinimumLength = 1)]
    string UserId,

    [param: Required]
    [param: Range(1, int.MaxValue)]
    int BranchId);

public record UpdateBarberRequest(
    [param: Required]
    [param: StringLength(450, MinimumLength = 1)]
    string UserId,

    [param: Required]
    [param: Range(1, int.MaxValue)]
    int BranchId);

public record BarberResponse(
    int Id,
    string UserId,
    string UserEmail,
    string UserName,
    int BranchId,
    string BranchAddress,
    string BranchCity);

public record PagedBarberResponse(
    IReadOnlyCollection<BarberResponse> Items,
    int PageNumber,
    int PageSize,
    int TotalCount);
