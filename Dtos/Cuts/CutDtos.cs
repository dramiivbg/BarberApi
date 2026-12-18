using System.ComponentModel.DataAnnotations;

namespace BarberApi.Dtos.Cuts;

public record CreateCutRequest(
    [param: Required]
    [param: StringLength(256, MinimumLength = 2)]
    string Name,

    [param: Required]
    [param: StringLength(1000, MinimumLength = 1)]
    string Description,

    [param: Required]
    decimal Price,

    [param: Required]
    int BranchId,

    [param: Url]
    [param: StringLength(2048)]
    string? ImageUrl);

public record UpdateCutRequest(
    [param: Required]
    [param: StringLength(256, MinimumLength = 2)]
    string Name,

    [param: Required]
    [param: StringLength(1000, MinimumLength = 1)]
    string Description,

    [param: Required]
    decimal Price,

    [param: Required]
    int BranchId,

    [param: Url]
    [param: StringLength(2048)]
    string? ImageUrl);

public record CutResponse(
    int Id,
    string Name,
    string Description,
    decimal Price,
    int BranchId,
    string BranchAddress,
    string BranchCity,
    string? ImageUrl);

public record PagedCutResponse(
    IReadOnlyCollection<CutResponse> Items,
    int PageNumber,
    int PageSize,
    int TotalCount);
