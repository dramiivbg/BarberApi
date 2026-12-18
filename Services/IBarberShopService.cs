using BarberApi.Dtos.BarberShops;

namespace BarberApi.Services;

public interface IBarberShopService
{
    Task<BarberShopResponse> CreateAsync(
        CreateBarberShopRequest request,
        string ownerId,
        CancellationToken cancellationToken);

    Task<PagedBarberShopResponse> ListAsync(
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task<BarberShopResponse> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<BarberShopResponse> UpdateAsync(
        int id,
        UpdateBarberShopRequest request,
        CancellationToken cancellationToken);
}
