using System.ComponentModel.DataAnnotations;

namespace BarberApi.Dtos.BarberShops;

public record CreateBarberShopRequest(
    [param: Required]
    [param: StringLength(256, MinimumLength = 2)]
    string Name,

    [param: Required]
    [param: EmailAddress]
    [param: StringLength(256)]
    string Email,

    [param: StringLength(1000)]
    string? Description,

    [param: Url]
    [param: StringLength(2048)]
    string? LogoUrl,

    [param: Url]
    [param: StringLength(2048)]
    string? CoverImageUrl);

public record UpdateBarberShopRequest(
    [param: Required]
    [param: StringLength(256, MinimumLength = 2)]
    string Name,

    [param: Required]
    [param: EmailAddress]
    [param: StringLength(256)]
    string Email,

    [param: StringLength(1000)]
    string? Description,

    [param: Url]
    [param: StringLength(2048)]
    string? LogoUrl,

    [param: Url]
    [param: StringLength(2048)]
    string? CoverImageUrl);

public record BarberShopResponse(
    int Id,
    string Name,
    string Email,
    string OwnerId,
    string? OwnerName,
    string? Description,
    string? LogoUrl,
    string? CoverImageUrl);

public record PagedBarberShopResponse(
    IReadOnlyCollection<BarberShopResponse> Items,
    int PageNumber,
    int PageSize,
    int TotalCount);
