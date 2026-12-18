using System.ComponentModel.DataAnnotations;

namespace BarberApi.Dtos.Governments;

public record CreateGovernmentRequest(
    [param: Required]
    [param: StringLength(450, MinimumLength = 1)]
    string AdminId,

    [param: Required]
    int BranchId);

public record UpdateGovernmentRequest(
    [param: Required]
    [param: StringLength(450, MinimumLength = 1)]
    string AdminId,

    [param: Required]
    int BranchId);

public record GovernmentResponse(
    int Id,
    string AdminId,
    string AdminEmail,
    int BranchId,
    string BranchAddress,
    string BranchCity);

public record PagedGovernmentResponse(
    IReadOnlyCollection<GovernmentResponse> Items,
    int PageNumber,
    int PageSize,
    int TotalCount);
