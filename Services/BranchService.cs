using BarberApi.Dtos.Branches;
using BarberApi.Exceptions;
using BarberApi.Models;
using BarberApi.Repositories;

namespace BarberApi.Services;

public sealed class BranchService(
    IBranchRepository repository,
    IGeocodingService geocodingService)
    : IBranchService
{
    private const int MaxPageSize = 100;

    public async Task<BranchResponse> CreateAsync(
        CreateBranchRequest request,
        CancellationToken cancellationToken)
    {
        await EnsureBarberShopExistsAsync(request.BarberShopId, cancellationToken);

        var branch = new Branches
        {
            BarberShopId = request.BarberShopId,
            Address = request.Address.Trim(),
            City = request.City.Trim(),
            PhoneNumber = request.PhoneNumber.Trim(),
            IsMainBranch = request.IsMainBranch,
            IsActive = true
        };

        await repository.AddAsync(branch, cancellationToken);
        var created = await repository.GetByIdAsync(branch.Id, cancellationToken);
        return Map(created!);
    }

    public async Task<PagedBranchResponse> ListAsync(
        int barberShopId,
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        if (!await repository.BarberShopExistsAsync(barberShopId, cancellationToken))
        {
            throw new NotFoundException("Barbería no encontrada.");
        }

        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var (items, totalCount) = await repository.GetPagedAsync(
            barberShopId,
            search,
            pageNumber,
            pageSize,
            cancellationToken);

        return new PagedBranchResponse(
            items.Select(Map).ToArray(),
            pageNumber,
            pageSize,
            totalCount);
    }

    public async Task<BranchResponse> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var branch = await repository.GetByIdAsync(id, cancellationToken);
        if (branch is null)
        {
            throw new NotFoundException("Sucursal no encontrada.");
        }

        return Map(branch);
    }

    public async Task<BranchResponse> UpdateAsync(
        int id,
        UpdateBranchRequest request,
        CancellationToken cancellationToken)
    {
        var branch = await repository.GetByIdAsync(id, cancellationToken);
        if (branch is null)
        {
            throw new NotFoundException("Sucursal no encontrada.");
        }

        await EnsureBarberShopExistsAsync(request.BarberShopId, cancellationToken);

        branch.BarberShopId = request.BarberShopId;
        branch.Address = request.Address.Trim();
        branch.City = request.City.Trim();
        branch.PhoneNumber = request.PhoneNumber.Trim();
        branch.IsMainBranch = request.IsMainBranch;

        await repository.UpdateAsync(branch, cancellationToken);
        var updated = await repository.GetByIdAsync(id, cancellationToken);
        return Map(updated!);
    }

    public async Task SetStatusAsync(
        int id,
        bool isActive,
        CancellationToken cancellationToken)
    {
        var branch = await repository.GetByIdAsync(id, cancellationToken);
        if (branch is null)
        {
            throw new NotFoundException("Sucursal no encontrada.");
        }

        branch.IsActive = isActive;
        await repository.UpdateAsync(branch, cancellationToken);
    }

    public async Task<IReadOnlyCollection<NearbyBranchResponse>> GetNearbyAsync(
        NearbyBranchesRequest request,
        CancellationToken cancellationToken)
    {
        var branches = await repository.GetActiveAsync(cancellationToken);
        var nearby = new List<NearbyBranchResponse>();

        foreach (var branch in branches)
        {
            var coordinates = await geocodingService.GetCoordinatesAsync(
                branch.Address,
                branch.City,
                cancellationToken);

            if (coordinates is null)
            {
                continue;
            }

            var distanceKm = CalculateDistanceKm(
                request.Latitude,
                request.Longitude,
                coordinates.Value.Latitude,
                coordinates.Value.Longitude);

            if (distanceKm <= request.RadiusKm)
            {
                nearby.Add(new NearbyBranchResponse(
                    branch.Id,
                    branch.BarberShopId,
                    branch.BarberShop.Name,
                    branch.Address,
                    branch.City,
                    branch.PhoneNumber,
                    branch.IsMainBranch,
                    coordinates.Value.Latitude,
                    coordinates.Value.Longitude,
                    Math.Round(distanceKm, 2)));
            }
        }

        return nearby
            .OrderBy(branch => branch.DistanceKm)
            .ToArray();
    }

    private async Task EnsureBarberShopExistsAsync(
        int barberShopId,
        CancellationToken cancellationToken)
    {
        if (!await repository.BarberShopExistsAsync(barberShopId, cancellationToken))
        {
            throw new NotFoundException("Barbería no encontrada.");
        }
    }

    private static BranchResponse Map(Branches branch)
    {
        return new BranchResponse(
            branch.Id,
            branch.BarberShopId,
            branch.BarberShop.Name,
            branch.Address,
            branch.City,
            branch.PhoneNumber,
            branch.IsMainBranch,
            branch.IsActive);
    }

    private static double CalculateDistanceKm(
        double latitude1,
        double longitude1,
        double latitude2,
        double longitude2)
    {
        const double earthRadiusKm = 6371.0;
        var latitudeDelta = DegreesToRadians(latitude2 - latitude1);
        var longitudeDelta = DegreesToRadians(longitude2 - longitude1);
        var latitude1Radians = DegreesToRadians(latitude1);
        var latitude2Radians = DegreesToRadians(latitude2);

        var haversine = Math.Pow(Math.Sin(latitudeDelta / 2), 2)
            + Math.Cos(latitude1Radians)
            * Math.Cos(latitude2Radians)
            * Math.Pow(Math.Sin(longitudeDelta / 2), 2);

        var centralAngle = 2 * Math.Atan2(
            Math.Sqrt(haversine),
            Math.Sqrt(1 - haversine));

        return earthRadiusKm * centralAngle;
    }

    private static double DegreesToRadians(double degrees) =>
        degrees * Math.PI / 180.0;
}
