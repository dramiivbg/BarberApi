using BarberApi.Dtos.Cuts;

namespace BarberApi.Services;

public interface ICutService
{
    Task<CutResponse> CreateAsync(
        CreateCutRequest request,
        CancellationToken cancellationToken);

    Task<PagedCutResponse> ListAsync(
        int branchId,
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task<CutResponse> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<CutResponse> UpdateAsync(
        int id,
        UpdateCutRequest request,
        CancellationToken cancellationToken);

    Task DeleteAsync(
        int id,
        CancellationToken cancellationToken);
}
