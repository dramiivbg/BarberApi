using BarberApi.Models;

namespace BarberApi.Repositories;

public interface IBarberShopRepository
{
    Task<BarberShop?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<BarberShop?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken);

    Task<(IReadOnlyCollection<BarberShop> Items, int TotalCount)> GetPagedAsync(
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task AddAsync(
        BarberShop barberShop,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        BarberShop barberShop,
        CancellationToken cancellationToken);
}
