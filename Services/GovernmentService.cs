using BarberApi.Dtos.Governments;
using BarberApi.Exceptions;
using BarberApi.Models;
using BarberApi.Repositories;
using Microsoft.AspNetCore.Identity;

namespace BarberApi.Services;

public sealed class GovernmentService(
    IGovernmentRepository repository,
    UserManager<User> userManager) : IGovernmentService
{
    private const int MaxPageSize = 100;

    public async Task<GovernmentResponse> CreateAsync(
        CreateGovernmentRequest request,
        CancellationToken cancellationToken)
    {
        await EnsureValidAssignmentAsync(
            request.AdminId,
            request.BranchId,
            null,
            cancellationToken);

        var government = new Governments
        {
            AdminId = request.AdminId,
            BranchId = request.BranchId
        };

        await repository.AddAsync(government, cancellationToken);
        var created = await repository.GetByIdAsync(government.Id, cancellationToken);
        return Map(created!);
    }

    public async Task<PagedGovernmentResponse> ListAsync(
        string adminId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var admin = await userManager.FindByIdAsync(adminId);
        if (admin is null)
        {
            throw new NotFoundException("Administrador no encontrado.");
        }
        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            throw new ConflictException("El usuario indicado no tiene el rol Admin.");
        }

        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var (items, totalCount) = await repository.GetPagedAsync(
            adminId,
            null,
            pageNumber,
            pageSize,
            cancellationToken);

        return new PagedGovernmentResponse(
            items.Select(Map).ToArray(),
            pageNumber,
            pageSize,
            totalCount);
    }

    public async Task<GovernmentResponse> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var government = await repository.GetByIdAsync(id, cancellationToken);
        if (government is null)
        {
            throw new NotFoundException("Asignación no encontrada.");
        }

        return Map(government);
    }

    public async Task<GovernmentResponse> UpdateAsync(
        int id,
        UpdateGovernmentRequest request,
        CancellationToken cancellationToken)
    {
        var government = await repository.GetByIdAsync(id, cancellationToken);
        if (government is null)
        {
            throw new NotFoundException("Asignación no encontrada.");
        }

        await EnsureValidAssignmentAsync(
            request.AdminId,
            request.BranchId,
            id,
            cancellationToken);

        government.AdminId = request.AdminId;
        government.BranchId = request.BranchId;

        await repository.UpdateAsync(government, cancellationToken);
        var updated = await repository.GetByIdAsync(id, cancellationToken);
        return Map(updated!);
    }

    public async Task DeleteAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var government = await repository.GetByIdAsync(id, cancellationToken);
        if (government is null)
        {
            throw new NotFoundException("Asignación no encontrada.");
        }

        await repository.DeleteAsync(government, cancellationToken);
    }

    private async Task EnsureValidAssignmentAsync(
        string adminId,
        int branchId,
        int? excludedId,
        CancellationToken cancellationToken)
    {
        var admin = await userManager.FindByIdAsync(adminId);
        if (admin is null)
        {
            throw new NotFoundException("Administrador no encontrado.");
        }
        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            throw new ConflictException("El usuario indicado no tiene el rol Admin.");
        }
        if (!await repository.BranchExistsAsync(branchId, cancellationToken))
        {
            throw new NotFoundException("Sucursal no encontrada.");
        }
        if (await repository.AssignmentExistsAsync(
            adminId,
            branchId,
            excludedId,
            cancellationToken))
        {
            throw new ConflictException(
                "El administrador ya está asignado a esta sucursal.");
        }
    }

    private static GovernmentResponse Map(Governments government)
    {
        return new GovernmentResponse(
            government.Id,
            government.AdminId,
            government.Admin.Email ?? government.Admin.UserName ?? string.Empty,
            government.BranchId,
            government.Branch.Address,
            government.Branch.City);
    }
}
