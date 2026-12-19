using BarberApi.Dtos.WorksHours;

namespace BarberApi.Services;

public interface IWorksHourService
{
    Task<WorksHourResponse> CreateAsync(
        CreateWorksHourRequest request,
        CancellationToken cancellationToken);

    Task<PagedWorksHourResponse> ListAsync(
        int branchId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task<WorksHourResponse> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<WorksHourResponse> UpdateAsync(
        int id,
        UpdateWorksHourRequest request,
        CancellationToken cancellationToken);

    Task DeleteAsync(
        int id,
        CancellationToken cancellationToken);
}
