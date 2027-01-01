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

/// <summary>Busca sucursales cercanas a unas coordenadas.</summary>
public record NearbyBranchesRequest(
    [param: Range(-90, 90)]
    double Latitude,
    [param: Range(-180, 180)]
    double Longitude,
    [param: Range(0.1, 500)]
    double RadiusKm = 10);

/// <summary>Representa una sucursal cercana y su distancia al punto solicitado.</summary>
public record NearbyBranchResponse(
    int Id,
    int BarberShopId,
    string BarberShopName,
    string Address,
    string City,
    string PhoneNumber,
    bool IsMainBranch,
    double Latitude,
    double Longitude,
    double DistanceKm);
