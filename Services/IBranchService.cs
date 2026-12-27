using BarberApi.Dtos.Branches;

namespace BarberApi.Services;

public interface IBranchService
{
    Task<BranchResponse> CreateAsync(
        CreateBranchRequest request,
        CancellationToken cancellationToken);

    Task<PagedBranchResponse> ListAsync(
        int barberShopId,
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task<BranchResponse> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<BranchResponse> UpdateAsync(
        int id,
        UpdateBranchRequest request,
        CancellationToken cancellationToken);

    Task SetStatusAsync(
        int id,
        bool isActive,
        CancellationToken cancellationToken);

    Task<IReadOnlyCollection<NearbyBranchResponse>> GetNearbyAsync(
        NearbyBranchesRequest request,
        CancellationToken cancellationToken);
}
