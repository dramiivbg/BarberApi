using BarberApi.Dtos.Branches;
using BarberApi.Exceptions;
using BarberApi.Models;
using BarberApi.Repositories;

namespace BarberApi.Services;

public sealed class BranchService(IBranchRepository repository)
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
}
