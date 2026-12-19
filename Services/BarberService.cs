using BarberApi.Dtos.Barbers;
using BarberApi.Exceptions;
using BarberApi.Models;
using BarberApi.Repositories;

namespace BarberApi.Services;

public sealed class BarberService(IBarberRepository repository)
    : IBarberService
{
    private const int MaxPageSize = 100;

    public async Task<BarberResponse> CreateAsync(
        CreateBarberRequest request,
        CancellationToken cancellationToken)
    {
        await EnsureValidAssignmentAsync(
            request.UserId,
            request.BranchId,
            null,
            cancellationToken);

        var barber = new Barber
        {
            userId = request.UserId,
            BranchId = request.BranchId
        };

        await repository.AddAsync(barber, cancellationToken);
        var created = await repository.GetByIdAsync(barber.Id, cancellationToken);
        return Map(created!);
    }

    public async Task<PagedBarberResponse> ListAsync(
        int? branchId,
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        if (branchId.HasValue
            && !await repository.BranchExistsAsync(branchId.Value, cancellationToken))
        {
            throw new NotFoundException("Sucursal no encontrada.");
        }

        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var (items, totalCount) = await repository.GetPagedAsync(
            branchId,
            search,
            pageNumber,
            pageSize,
            cancellationToken);

        return new PagedBarberResponse(
            items.Select(Map).ToArray(),
            pageNumber,
            pageSize,
            totalCount);
    }

    public async Task<BarberResponse> GetByIdAsync(
        int id,
        string? authenticatedUserId,
        bool isAdmin,
        bool isSuperAdmin,
        CancellationToken cancellationToken)
    {
        var barber = await repository.GetByIdAsync(id, cancellationToken);
        if (barber is null)
        {
            throw new NotFoundException("Barbero no encontrado.");
        }

        if (!isAdmin
            && !isSuperAdmin
            && !string.Equals(
                barber.userId,
                authenticatedUserId,
                StringComparison.Ordinal))
        {
            throw new ForbiddenException(
                "Solo puedes consultar tu asignación como barbero.");
        }

        return Map(barber);
    }

    public async Task<BarberResponse> UpdateAsync(
        int id,
        UpdateBarberRequest request,
        CancellationToken cancellationToken)
    {
        var barber = await repository.GetByIdAsync(id, cancellationToken);
        if (barber is null)
        {
            throw new NotFoundException("Barbero no encontrado.");
        }

        await EnsureValidAssignmentAsync(
            request.UserId,
            request.BranchId,
            id,
            cancellationToken);

        barber.userId = request.UserId;
        barber.BranchId = request.BranchId;

        await repository.UpdateAsync(barber, cancellationToken);
        var updated = await repository.GetByIdAsync(id, cancellationToken);
        return Map(updated!);
    }

    public async Task DeleteAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var barber = await repository.GetByIdAsync(id, cancellationToken);
        if (barber is null)
        {
            throw new NotFoundException("Barbero no encontrado.");
        }

        if (await repository.HasReservationsAsync(id, cancellationToken))
        {
            throw new ConflictException(
                "No se puede eliminar el barbero porque tiene reservas asociadas.");
        }

        await repository.DeleteAsync(barber, cancellationToken);
    }

    private async Task EnsureValidAssignmentAsync(
        string userId,
        int branchId,
        int? excludedBarberId,
        CancellationToken cancellationToken)
    {
        if (!await repository.UserExistsAsync(userId, cancellationToken))
        {
            throw new NotFoundException("Usuario no encontrado.");
        }
        if (!await repository.BranchExistsAsync(branchId, cancellationToken))
        {
            throw new NotFoundException("Sucursal no encontrada.");
        }
        if (await repository.AssignmentExistsAsync(
            userId,
            branchId,
            excludedBarberId,
            cancellationToken))
        {
            throw new ConflictException(
                "El usuario ya está asignado como barbero en esta sucursal.");
        }
    }

    private static BarberResponse Map(Barber barber)
    {
        return new BarberResponse(
            barber.Id,
            barber.userId,
            barber.User.Email ?? string.Empty,
            barber.User.UserName ?? string.Empty,
            barber.BranchId,
            barber.Branch.Address,
            barber.Branch.City);
    }
}
