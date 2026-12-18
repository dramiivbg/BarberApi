using System.ComponentModel.DataAnnotations;

namespace BarberApi.Dtos.Branches;

public record CreateBranchRequest(
    [param: Required]
    int BarberShopId,

    [param: Required]
    [param: StringLength(500, MinimumLength = 3)]
    string Address,

    [param: Required]
    [param: StringLength(100, MinimumLength = 2)]
    string City,

    [param: Required]
    [param: Phone]
    [param: StringLength(20, MinimumLength = 7)]
    string PhoneNumber,

    bool IsMainBranch);

public record UpdateBranchRequest(
    [param: Required]
    int BarberShopId,

    [param: Required]
    [param: StringLength(500, MinimumLength = 3)]
    string Address,

    [param: Required]
    [param: StringLength(100, MinimumLength = 2)]
    string City,

    [param: Required]
    [param: Phone]
    [param: StringLength(20, MinimumLength = 7)]
    string PhoneNumber,

    bool IsMainBranch);

public record SetBranchStatusRequest(
    [param: Required]
    bool IsActive);

public record BranchResponse(
    int Id,
    int BarberShopId,
    string BarberShopName,
    string Address,
    string City,
    string PhoneNumber,
    bool IsMainBranch,
    bool IsActive);

public record PagedBranchResponse(
    IReadOnlyCollection<BranchResponse> Items,
    int PageNumber,
    int PageSize,
    int TotalCount);
