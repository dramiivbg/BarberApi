using BarberApi.Dtos.Barbers;

namespace BarberApi.Services;

public interface IBarberService
{
    Task<BarberResponse> CreateAsync(
        CreateBarberRequest request,
        CancellationToken cancellationToken);

    Task<PagedBarberResponse> ListAsync(
        int? branchId,
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task<BarberResponse> GetByIdAsync(
        int id,
        string? authenticatedUserId,
        bool isAdmin,
        bool isSuperAdmin,
        CancellationToken cancellationToken);

    Task<BarberResponse> UpdateAsync(
        int id,
        UpdateBarberRequest request,
        CancellationToken cancellationToken);

    Task DeleteAsync(
        int id,
        CancellationToken cancellationToken);
}
