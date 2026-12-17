using BarberApi.Dtos.Auth;

namespace BarberApi.Services;

public interface IAuthService
{
    Task<EmailConfirmationResponse> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken);

    Task<EmailConfirmationResponse> ConfirmEmailAsync(
        ConfirmEmailRequest request,
        CancellationToken cancellationToken);

    Task<EmailConfirmationResponse> ResendEmailConfirmationAsync(
        string email,
        CancellationToken cancellationToken);

    Task<AuthResponse> LoginAsync(
        LoginRequest request,
        string? ipAddress,
        CancellationToken cancellationToken);

    Task<AuthResponse> RefreshAsync(
        RefreshRequest request,
        string? ipAddress,
        CancellationToken cancellationToken);

    Task CreateAdminAsync(
        CreateAdminRequest request,
        CancellationToken cancellationToken);
}
