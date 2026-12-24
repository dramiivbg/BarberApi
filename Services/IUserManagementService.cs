using BarberApi.Dtos.Users;

namespace BarberApi.Services;

public interface IUserManagementService
{
    Task<UserResponse> CreateUserAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken);

    Task<PagedResponse<UserResponse>> ListUsersAsync(
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task<PagedResponse<UserResponse>> ListSuperAdminsAsync(
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task<UserResponse> UpdateSuperAdminAsync(
        string userId,
        UpdateUserRequest request,
        CancellationToken cancellationToken);

    Task<UserResponse> GetUserByIdAsync(
        string userId,
        string? authenticatedUserId,
        bool isAdmin,
        bool isSuperAdmin,
        CancellationToken cancellationToken);

    Task<UserResponse> UpdateUserAsync(
        string userId,
        UpdateUserRequest request,
        CancellationToken cancellationToken);

    Task SetUserStatusAsync(
        string userId,
        bool isActive,
        CancellationToken cancellationToken);

    Task SendUserPasswordResetAsync(
        SendPasswordResetRequest request,
        CancellationToken cancellationToken);

    Task ResetUserPasswordAsync(
        ResetPasswordRequest request,
        CancellationToken cancellationToken);

    Task<UserResponse> CreateAdminAsync(
        CreateAdminRequest request,
        CancellationToken cancellationToken);

    Task<PagedResponse<UserResponse>> ListAdminsAsync(
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task<UserResponse> GetAdminByIdAsync(
        string userId,
        CancellationToken cancellationToken);

    Task<UserResponse> UpdateAdminAsync(
        string userId,
        UpdateUserRequest request,
        CancellationToken cancellationToken);

    Task SetAdminStatusAsync(
        string userId,
        bool isActive,
        CancellationToken cancellationToken);

    Task SendAdminPasswordResetAsync(
        SendPasswordResetRequest request,
        CancellationToken cancellationToken);

    Task ResetAdminPasswordAsync(
        ResetPasswordRequest request,
        CancellationToken cancellationToken);
}
