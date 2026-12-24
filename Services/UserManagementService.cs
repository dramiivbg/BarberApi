using BarberApi.Dtos.Users;
using BarberApi.Exceptions;
using BarberApi.Models;
using BarberApi.Repositories;
using Microsoft.AspNetCore.Identity;

namespace BarberApi.Services;

public sealed class UserManagementService(
    UserManager<User> userManager,
    RoleManager<IdentityRole> roleManager,
    IUserManagementRepository repository,
    IConfiguration configuration,
    IEmailService emailService) : IUserManagementService
{
    private const int MaxPageSize = 100;
    private const string UserRole = "User";
    private const string AdminRole = "Admin";
    private const string SuperAdminRole = "SuperAdmin";

    public Task<UserResponse> CreateUserAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken) =>
        CreateAccountAsync(request, UserRole, cancellationToken);

    public Task<PagedResponse<UserResponse>> ListUsersAsync(
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken) =>
        ListByRoleAsync(UserRole, search, pageNumber, pageSize, cancellationToken);

    public Task<PagedResponse<UserResponse>> ListSuperAdminsAsync(
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken) =>
        ListByRoleAsync(SuperAdminRole, search, pageNumber, pageSize, cancellationToken);

    public Task<UserResponse> UpdateSuperAdminAsync(
        string userId,
        UpdateUserRequest request,
        CancellationToken cancellationToken) =>
        UpdateByRoleAsync(userId, request, SuperAdminRole, cancellationToken);

    public async Task<UserResponse> GetUserByIdAsync(
        string userId,
        string? authenticatedUserId,
        bool isAdmin,
        bool isSuperAdmin,
        CancellationToken cancellationToken)
    {
        if (!isAdmin
            && !isSuperAdmin
            && !string.Equals(
                userId,
                authenticatedUserId,
                StringComparison.Ordinal))
        {
            throw new ForbiddenException(
                "Solo puedes consultar tu propia información de usuario.");
        }

        return await GetByRoleAsync(userId, UserRole, cancellationToken);
    }

    public Task<UserResponse> UpdateUserAsync(
        string userId,
        UpdateUserRequest request,
        CancellationToken cancellationToken) =>
        UpdateByRoleAsync(userId, request, UserRole, cancellationToken);

    public Task SetUserStatusAsync(
        string userId,
        bool isActive,
        CancellationToken cancellationToken) =>
        SetStatusByRoleAsync(userId, isActive, UserRole, cancellationToken);

    public Task SendUserPasswordResetAsync(
        SendPasswordResetRequest request,
        CancellationToken cancellationToken) =>
        SendPasswordResetAsync(request.Email, UserRole, cancellationToken);

    public Task ResetUserPasswordAsync(
        ResetPasswordRequest request,
        CancellationToken cancellationToken) =>
        ResetPasswordAsync(request, UserRole);

    public Task<UserResponse> CreateAdminAsync(
        CreateAdminRequest request,
        CancellationToken cancellationToken) =>
        CreateAdminAccountAsync(request, cancellationToken);

    public Task<PagedResponse<UserResponse>> ListAdminsAsync(
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken) =>
        ListByRoleAsync(AdminRole, search, pageNumber, pageSize, cancellationToken);

    public Task<UserResponse> GetAdminByIdAsync(
        string userId,
        CancellationToken cancellationToken) =>
        GetByRoleAsync(userId, AdminRole, cancellationToken);

    public Task<UserResponse> UpdateAdminAsync(
        string userId,
        UpdateUserRequest request,
        CancellationToken cancellationToken) =>
        UpdateByRoleAsync(userId, request, AdminRole, cancellationToken);

    public Task SetAdminStatusAsync(
        string userId,
        bool isActive,
        CancellationToken cancellationToken) =>
        SetStatusByRoleAsync(userId, isActive, AdminRole, cancellationToken);

    public Task SendAdminPasswordResetAsync(
        SendPasswordResetRequest request,
        CancellationToken cancellationToken) =>
        SendPasswordResetAsync(request.Email, AdminRole, cancellationToken);

    public Task ResetAdminPasswordAsync(
        ResetPasswordRequest request,
        CancellationToken cancellationToken) =>
        ResetPasswordAsync(request, AdminRole);

    private Task<UserResponse> CreateAdminAccountAsync(
        CreateAdminRequest request,
        CancellationToken cancellationToken)
    {
        var createRequest = new CreateUserRequest(
            request.UserName,
            request.Email,
            request.PhoneNumber,
            request.Password,
            request.ConfirmPassword);

        return CreateAccountAsync(createRequest, AdminRole, cancellationToken);
    }

    private async Task<UserResponse> CreateAccountAsync(
        CreateUserRequest request,
        string roleName,
        CancellationToken cancellationToken)
    {
        if (!string.Equals(request.Password, request.ConfirmPassword, StringComparison.Ordinal))
        {
            throw new ConflictException("La contraseña y su confirmación no coinciden.");
        }

        var email = request.Email.Trim();
        var userName = request.UserName.Trim();
        var phoneNumber = request.PhoneNumber.Trim();

        if (await userManager.FindByEmailAsync(email) is not null)
        {
            throw new ConflictException("Ya existe una cuenta con ese correo.");
        }
        if (await userManager.FindByNameAsync(userName) is not null)
        {
            throw new ConflictException("Ya existe una cuenta con ese nombre de usuario.");
        }

        var user = new User
        {
            UserName = userName,
            Email = email,
            EmailConfirmed = false,
            PhoneNumber = phoneNumber,
            PhoneNumberConfirmed = false,
            LockoutEnabled = true
        };

        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            throw new ConflictException(string.Join(" ", createResult.Errors.Select(error => error.Description)));
        }

        await EnsureRoleAsync(roleName);
        var roleResult = await userManager.AddToRoleAsync(user, roleName);
        if (!roleResult.Succeeded)
        {
            throw new ConflictException(string.Join(" ", roleResult.Errors.Select(error => error.Description)));
        }

        await SendEmailConfirmationAsync(user, cancellationToken);
        return await MapUserAsync(user);
    }

    private async Task<PagedResponse<UserResponse>> ListByRoleAsync(
        string roleName,
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var (items, totalCount) = await repository.GetByRoleAsync(
            roleName,
            search,
            pageNumber,
            pageSize,
            cancellationToken);

        var responses = new List<UserResponse>(items.Count);
        foreach (var user in items)
        {
            responses.Add(await MapUserAsync(user));
        }

        return new PagedResponse<UserResponse>(
            responses,
            pageNumber,
            pageSize,
            totalCount);
    }

    private async Task<UserResponse> GetByRoleAsync(
        string userId,
        string roleName,
        CancellationToken cancellationToken)
    {
        var user = await repository.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            throw new NotFoundException("Usuario no encontrado.");
        }
        if (!await userManager.IsInRoleAsync(user, roleName))
        {
            throw new NotFoundException("Usuario no encontrado.");
        }
        return await MapUserAsync(user);
    }

    private async Task<UserResponse> UpdateByRoleAsync(
        string userId,
        UpdateUserRequest request,
        string roleName,
        CancellationToken cancellationToken)
    {
        var user = await repository.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            throw new NotFoundException("Usuario no encontrado.");
        }
        if (!await userManager.IsInRoleAsync(user, roleName))
        {
            throw new NotFoundException("Usuario no encontrado.");
        }

        var email = request.Email.Trim();
        var userName = request.UserName.Trim();
        var existingEmail = await userManager.FindByEmailAsync(email);
        if (existingEmail is not null && existingEmail.Id != user.Id)
        {
            throw new ConflictException("Ya existe una cuenta con ese correo.");
        }
        var existingName = await userManager.FindByNameAsync(userName);
        if (existingName is not null && existingName.Id != user.Id)
        {
            throw new ConflictException("Ya existe una cuenta con ese nombre de usuario.");
        }

        var emailChanged = !string.Equals(
            user.Email,
            email,
            StringComparison.OrdinalIgnoreCase);

        user.UserName = userName;
        user.Email = email;
        user.PhoneNumber = request.PhoneNumber.Trim();
        if (emailChanged)
        {
            user.EmailConfirmed = false;
        }

        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            throw new ConflictException(string.Join(" ", updateResult.Errors.Select(error => error.Description)));
        }

        if (emailChanged)
        {
            await repository.RevokeAllRefreshTokensAsync(user.Id, cancellationToken);

            var securityStampResult = await userManager.UpdateSecurityStampAsync(user);
            if (!securityStampResult.Succeeded)
            {
                throw new ConflictException(
                    string.Join(" ", securityStampResult.Errors.Select(error => error.Description)));
            }

            await SendEmailConfirmationAsync(user, cancellationToken);
        }

        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            if (!string.Equals(request.Password, request.ConfirmPassword, StringComparison.Ordinal))
            {
                throw new ConflictException("La contraseña y su confirmación no coinciden.");
            }
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var passwordResult = await userManager.ResetPasswordAsync(user, token, request.Password);
            if (!passwordResult.Succeeded)
            {
                throw new ConflictException(string.Join(" ", passwordResult.Errors.Select(error => error.Description)));
            }

            await repository.RevokeAllRefreshTokensAsync(user.Id, cancellationToken);
        }

        return await MapUserAsync(user);
    }

    private async Task SetStatusByRoleAsync(
        string userId,
        bool isActive,
        string roleName,
        CancellationToken cancellationToken)
    {
        var user = await repository.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            throw new NotFoundException("Usuario no encontrado.");
        }
        if (!await userManager.IsInRoleAsync(user, roleName))
        {
            throw new NotFoundException("Usuario no encontrado.");
        }

        var enabledResult = await userManager.SetLockoutEnabledAsync(user, true);
        if (!enabledResult.Succeeded)
        {
            throw new ConflictException(string.Join(" ", enabledResult.Errors.Select(error => error.Description)));
        }

        var lockoutResult = isActive
            ? await userManager.SetLockoutEndDateAsync(user, null)
            : await userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
        if (!lockoutResult.Succeeded)
        {
            throw new ConflictException(string.Join(" ", lockoutResult.Errors.Select(error => error.Description)));
        }
    }

    private async Task<UserResponse> MapUserAsync(User user)
    {
        var roles = await userManager.GetRolesAsync(user);
        var isActive = !user.LockoutEnabled
            || user.LockoutEnd is null
            || user.LockoutEnd <= DateTimeOffset.UtcNow;

        return new UserResponse(
            user.Id,
            user.UserName ?? string.Empty,
            user.Email ?? string.Empty,
            user.PhoneNumber,
            user.EmailConfirmed,
            isActive,
            roles.ToArray());
    }

    private async Task SendPasswordResetAsync(
        string email,
        string roleName,
        CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(email.Trim());
        if (user is null)
        {
            throw new NotFoundException("Usuario no encontrado.");
        }
        if (!await userManager.IsInRoleAsync(user, roleName))
        {
            throw new NotFoundException("Usuario no encontrado.");
        }
        if (string.IsNullOrWhiteSpace(user.Email))
        {
            throw new ConflictException("El usuario no tiene un correo configurado.");
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var frontendBaseUrl = configuration["Frontend:BaseUrl"]?.TrimEnd('/');

        if (string.IsNullOrWhiteSpace(frontendBaseUrl))
        {
            throw new InvalidOperationException(
                "La URL base del frontend no está configurada.");
        }

        var resetUrl =
            $"{frontendBaseUrl}/changePassword"
            + $"?userId={Uri.EscapeDataString(user.Id)}"
            + $"&token={Uri.EscapeDataString(token)}";

        await emailService.SendAsync(
            user.Email,
            "Restablece tu contraseña en barberApp",
            "<p>Hola,</p>"
            + "<p>Solicitaste restablecer tu contraseña.</p>"
            + $"<p><a href=\"{System.Net.WebUtility.HtmlEncode(resetUrl)}\">Cambiar contraseña</a></p>"
            + "<p>Si tú no solicitaste este cambio, puedes ignorar este correo.</p>",
            cancellationToken);
    }

    private async Task ResetPasswordAsync(
        ResetPasswordRequest request,
        string roleName)
    {
        if (!string.Equals(request.NewPassword, request.ConfirmPassword, StringComparison.Ordinal))
        {
            throw new ConflictException("La contraseña y su confirmación no coinciden.");
        }

        var user = await userManager.FindByIdAsync(request.UserId);
        if (user is null)
        {
            throw new NotFoundException("Usuario no encontrado.");
        }
        if (!await userManager.IsInRoleAsync(user, roleName))
        {
            throw new NotFoundException("Usuario no encontrado.");
        }

        var token = NormalizeResetToken(request.Token);
        var result = await userManager.ResetPasswordAsync(
            user,
            token,
            request.NewPassword);
        if (!result.Succeeded)
        {
            throw new BadRequestException(
                "El enlace de restablecimiento no es válido o expiró.");
        }
    }

    private static string NormalizeResetToken(string token)
    {
        var normalized = token.Trim();
        for (var i = 0; i < 2 && normalized.Contains('%', StringComparison.Ordinal); i++)
        {
            normalized = Uri.UnescapeDataString(normalized);
        }

        return normalized;
    }

    private async Task SendEmailConfirmationAsync(
        User user,
        CancellationToken cancellationToken)
    {
        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var publicBaseUrl = configuration["Smtp:PublicBaseUrl"]?.TrimEnd('/');
        if (string.IsNullOrWhiteSpace(publicBaseUrl))
        {
            throw new InvalidOperationException(
                "La URL pública de confirmación no está configurada.");
        }

        var confirmationUrl =
            $"{publicBaseUrl}/api/auth/confirm-email"
            + $"?userId={Uri.EscapeDataString(user.Id)}"
            + $"&token={Uri.EscapeDataString(token)}";

        await emailService.SendAsync(
            user.Email ?? string.Empty,
            "Confirma tu correo en barberApp",
            "<p>Hola,</p>"
            + "<p>Confirma tu correo para activar tu cuenta y continuar.</p>"
            + $"<p><a href=\"{System.Net.WebUtility.HtmlEncode(confirmationUrl)}\">Confirmar correo</a></p>"
            + "<p>Si tú no creaste esta cuenta, puedes ignorar este correo.</p>",
            cancellationToken);
    }

    private async Task EnsureRoleAsync(string roleName)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            var result = await roleManager.CreateAsync(new IdentityRole(roleName));
            if (!result.Succeeded)
            {
                throw new ConflictException(
                    string.Join(" ", result.Errors.Select(error => error.Description)));
            }
        }
    }
}
