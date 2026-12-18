using BarberApi.Models;

namespace BarberApi.Repositories;

public interface IUserManagementRepository
{
    Task<(IReadOnlyCollection<User> Items, int TotalCount)> GetByRoleAsync(
        string roleName,
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task<User?> GetByIdAsync(
        string userId,
        CancellationToken cancellationToken);

    Task RevokeAllRefreshTokensAsync(
        string userId,
        CancellationToken cancellationToken);
}
