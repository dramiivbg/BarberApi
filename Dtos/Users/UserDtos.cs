using System.ComponentModel.DataAnnotations;

namespace BarberApi.Dtos.Users;

public record CreateUserRequest(
    [param: Required]
    [param: StringLength(256, MinimumLength = 3)]
    string UserName,

    [param: Required]
    [param: EmailAddress]
    [param: StringLength(256)]
    string Email,

    [param: Required]
    [param: Phone]
    [param: StringLength(20, MinimumLength = 7)]
    string PhoneNumber,

    [param: Required]
    [param: StringLength(128, MinimumLength = 8)]
    string Password,

    [param: Required]
    string ConfirmPassword);

public record CreateAdminRequest(
    [param: Required]
    [param: StringLength(256, MinimumLength = 3)]
    string UserName,

    [param: Required]
    [param: EmailAddress]
    [param: StringLength(256)]
    string Email,

    [param: Required]
    [param: Phone]
    [param: StringLength(20, MinimumLength = 7)]
    string PhoneNumber,

    [param: Required]
    [param: StringLength(128, MinimumLength = 8)]
    string Password,

    [param: Required]
    string ConfirmPassword);

public record UpdateUserRequest(
    [param: Required]
    [param: StringLength(256, MinimumLength = 3)]
    string UserName,

    [param: Required]
    [param: EmailAddress]
    [param: StringLength(256)]
    string Email,

    [param: Required]
    [param: Phone]
    [param: StringLength(20, MinimumLength = 7)]
    string PhoneNumber,

    [param: StringLength(128, MinimumLength = 8)]
    string? Password,

    string? ConfirmPassword);

public record SetUserStatusRequest(
    [param: Required]
    bool IsActive);

public record SendPasswordResetRequest(
    [param: Required]
    [param: EmailAddress]
    [param: StringLength(256)]
    string Email);

public record ResetPasswordRequest(
    [param: Required]
    string UserId,

    [param: Required]
    string Token,

    [param: Required]
    [param: StringLength(128, MinimumLength = 8)]
    string NewPassword,

    [param: Required]
    string ConfirmPassword);

public record UserResponse(
    string Id,
    string UserName,
    string Email,
    string? PhoneNumber,
    bool EmailConfirmed,
    bool IsActive,
    IReadOnlyCollection<string> Roles);

public record PagedResponse<T>(
    IReadOnlyCollection<T> Items,
    int PageNumber,
    int PageSize,
    int TotalCount);
