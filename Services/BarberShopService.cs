using BarberApi.Dtos.BarberShops;
using BarberApi.Exceptions;
using BarberApi.Models;
using BarberApi.Repositories;

namespace BarberApi.Services;

public sealed class BarberShopService(IBarberShopRepository repository)
    : IBarberShopService
{
    private const int MaxPageSize = 100;

    public async Task<BarberShopResponse> CreateAsync(
        CreateBarberShopRequest request,
        string ownerId,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();
        if (await repository.GetByEmailAsync(email, cancellationToken) is not null)
        {
            throw new ConflictException("Ya existe una barbería con ese correo.");
        }

        var barberShop = new BarberShop
        {
            Name = request.Name.Trim(),
            Email = email,
            OwnerId = ownerId,
            Description = request.Description?.Trim(),
            LogoUrl = request.LogoUrl?.Trim(),
            CoverImageUrl = request.CoverImageUrl?.Trim()
        };

        await repository.AddAsync(barberShop, cancellationToken);
        var created = await repository.GetByIdAsync(barberShop.Id, cancellationToken);
        return Map(created!);
    }

    public async Task<PagedBarberShopResponse> ListAsync(
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var (items, totalCount) = await repository.GetPagedAsync(
            search,
            pageNumber,
            pageSize,
            cancellationToken);

        return new PagedBarberShopResponse(
            items.Select(Map).ToArray(),
            pageNumber,
            pageSize,
            totalCount);
    }

    public async Task<BarberShopResponse> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var barberShop = await repository.GetByIdAsync(id, cancellationToken);
        if (barberShop is null)
        {
            throw new NotFoundException("Barbería no encontrada.");
        }

        return Map(barberShop);
    }

    public async Task<BarberShopResponse> UpdateAsync(
        int id,
        UpdateBarberShopRequest request,
        CancellationToken cancellationToken)
    {
        var barberShop = await repository.GetByIdAsync(id, cancellationToken);
        if (barberShop is null)
        {
            throw new NotFoundException("Barbería no encontrada.");
        }

        var email = request.Email.Trim();
        var existing = await repository.GetByEmailAsync(email, cancellationToken);
        if (existing is not null && existing.Id != id)
        {
            throw new ConflictException("Ya existe una barbería con ese correo.");
        }

        barberShop.Name = request.Name.Trim();
        barberShop.Email = email;
        barberShop.Description = request.Description?.Trim();
        barberShop.LogoUrl = request.LogoUrl?.Trim();
        barberShop.CoverImageUrl = request.CoverImageUrl?.Trim();

        await repository.UpdateAsync(barberShop, cancellationToken);
        return Map(barberShop);
    }

    private static BarberShopResponse Map(BarberShop barberShop)
    {
        return new BarberShopResponse(
            barberShop.Id,
            barberShop.Name,
            barberShop.Email,
            barberShop.OwnerId,
            barberShop.Owner?.UserName,
            barberShop.Description,
            barberShop.LogoUrl,
            barberShop.CoverImageUrl);
    }
}
