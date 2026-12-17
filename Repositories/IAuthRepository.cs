using BarberApi.Models;

namespace BarberApi.Repositories;

public interface IAuthRepository
{
    Task<RefreshToken?> GetActiveRefreshTokenAsync(
        string tokenHash,
        CancellationToken cancellationToken);

    Task AddRefreshTokenAsync(
        RefreshToken refreshToken,
        CancellationToken cancellationToken);

    Task RevokeRefreshTokenAsync(
        RefreshToken refreshToken,
        string replacementTokenHash,
        CancellationToken cancellationToken);
}
