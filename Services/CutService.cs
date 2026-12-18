using BarberApi.Dtos.Cuts;
using BarberApi.Exceptions;
using BarberApi.Models;
using BarberApi.Repositories;

namespace BarberApi.Services;

public sealed class CutService(ICutRepository repository)
    : ICutService
{
    private const int MaxPageSize = 100;
    private const decimal MinPrice = 0.01m;
    private const decimal MaxPrice = 999999999.99m;

    public async Task<CutResponse> CreateAsync(
        CreateCutRequest request,
        CancellationToken cancellationToken)
    {
        ValidatePrice(request.Price);
        await EnsureBranchExistsAsync(request.BranchId, cancellationToken);

        if (await repository.ExistsInBranchAsync(
            request.Name,
            request.BranchId,
            null,
            cancellationToken))
        {
            throw new ConflictException("Ya existe un corte con ese nombre en la sucursal.");
        }

        var cut = new Cut
        {
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            Price = request.Price,
            BranchId = request.BranchId,
            ImageUrl = request.ImageUrl?.Trim()
        };

        await repository.AddAsync(cut, cancellationToken);
        var created = await repository.GetByIdAsync(cut.Id, cancellationToken);
        return Map(created!);
    }

    public async Task<PagedCutResponse> ListAsync(
        int branchId,
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        await EnsureBranchExistsAsync(branchId, cancellationToken);

        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var (items, totalCount) = await repository.GetPagedAsync(
            branchId,
            search,
            pageNumber,
            pageSize,
            cancellationToken);

        return new PagedCutResponse(
            items.Select(Map).ToArray(),
            pageNumber,
            pageSize,
            totalCount);
    }

    public async Task<CutResponse> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var cut = await repository.GetByIdAsync(id, cancellationToken);
        if (cut is null)
        {
            throw new NotFoundException("Corte no encontrado.");
        }

        return Map(cut);
    }

    public async Task<CutResponse> UpdateAsync(
        int id,
        UpdateCutRequest request,
        CancellationToken cancellationToken)
    {
        ValidatePrice(request.Price);
        var cut = await repository.GetByIdAsync(id, cancellationToken);
        if (cut is null)
        {
            throw new NotFoundException("Corte no encontrado.");
        }

        await EnsureBranchExistsAsync(request.BranchId, cancellationToken);

        if (await repository.ExistsInBranchAsync(
            request.Name,
            request.BranchId,
            id,
            cancellationToken))
        {
            throw new ConflictException("Ya existe un corte con ese nombre en la sucursal.");
        }

        cut.Name = request.Name.Trim();
        cut.Description = request.Description.Trim();
        cut.Price = request.Price;
        cut.BranchId = request.BranchId;
        cut.ImageUrl = request.ImageUrl?.Trim();

        await repository.UpdateAsync(cut, cancellationToken);
        var updated = await repository.GetByIdAsync(id, cancellationToken);
        return Map(updated!);
    }

    public async Task DeleteAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var cut = await repository.GetByIdAsync(id, cancellationToken);
        if (cut is null)
        {
            throw new NotFoundException("Corte no encontrado.");
        }

        if (await repository.HasReservationsAsync(id, cancellationToken))
        {
            throw new ConflictException(
                "No se puede eliminar el corte porque tiene reservas asociadas.");
        }

        await repository.DeleteAsync(cut, cancellationToken);
    }

    private async Task EnsureBranchExistsAsync(
        int branchId,
        CancellationToken cancellationToken)
    {
        if (!await repository.BranchExistsAsync(branchId, cancellationToken))
        {
            throw new NotFoundException("Sucursal no encontrada.");
        }
    }

    private static void ValidatePrice(decimal price)
    {
        if (price < MinPrice || price > MaxPrice)
        {
            throw new ConflictException(
                "El precio debe estar entre 0.01 y 999999999.99.");
        }
    }

    private static CutResponse Map(Cut cut)
    {
        return new CutResponse(
            cut.Id,
            cut.Name,
            cut.Description,
            cut.Price,
            cut.BranchId,
            cut.Branch.Address,
            cut.Branch.City,
            cut.ImageUrl);
    }
}
