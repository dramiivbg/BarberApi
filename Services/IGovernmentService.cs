using BarberApi.Dtos.Governments;

namespace BarberApi.Services;

public interface IGovernmentService
{
    Task<GovernmentResponse> CreateAsync(
        CreateGovernmentRequest request,
        CancellationToken cancellationToken);

    Task<PagedGovernmentResponse> ListAsync(
        string adminId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task<GovernmentResponse> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<GovernmentResponse> UpdateAsync(
        int id,
        UpdateGovernmentRequest request,
        CancellationToken cancellationToken);

    Task DeleteAsync(
        int id,
        CancellationToken cancellationToken);
}
