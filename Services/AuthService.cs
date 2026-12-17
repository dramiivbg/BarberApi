using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Net;
using System.Net.Mail;
using BarberApi.Dtos.Auth;
using BarberApi.Exceptions;
using BarberApi.Models;
using BarberApi.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace BarberApi.Services;

public sealed class AuthService(
    UserManager<User> userManager,
    RoleManager<IdentityRole> roleManager,
    IAuthRepository authRepository,
    IConfiguration configuration,
    ILogger<AuthService> logger) : IAuthService
{
    private const string UserRole = "User";
    private const string AdminRole = "Admin";
    private const string SuperAdminRole = "SuperAdmin";

    public async Task<EmailConfirmationResponse> RegisterAsync(
        RegisterRequest request,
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
            PhoneNumberConfirmed = false
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            throw new ConflictException(string.Join(" ", result.Errors.Select(error => error.Description)));
        }

        await EnsureRoleAsync(UserRole);
        var roleResult = await userManager.AddToRoleAsync(user, UserRole);
        if (!roleResult.Succeeded)
        {
            throw new ConflictException(string.Join(" ", roleResult.Errors.Select(error => error.Description)));
        }

        await SendEmailConfirmationAsync(user, cancellationToken);
        return new EmailConfirmationResponse(
            "Usuario creado. Revisa tu correo para confirmar la cuenta.");
    }

    public async Task<EmailConfirmationResponse> ConfirmEmailAsync(
        ConfirmEmailRequest request,
        CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.UserId);
        if (user is null)
        {
            throw new NotFoundException("Usuario no encontrado.");
        }

        if (user.EmailConfirmed)
        {
            return new EmailConfirmationResponse("El correo ya estaba confirmado.");
        }

        var result = await userManager.ConfirmEmailAsync(user, request.Token);
        if (!result.Succeeded)
        {
            throw new BadRequestException(
                "El enlace de confirmación no es válido o expiró.");
        }

        return new EmailConfirmationResponse("Correo confirmado correctamente.");
    }

    public async Task<EmailConfirmationResponse> ResendEmailConfirmationAsync(
        string email,
        CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(email.Trim());
        if (user is null)
        {
            throw new NotFoundException("Usuario no encontrado.");
        }

        if (user.EmailConfirmed)
        {
            return new EmailConfirmationResponse("El correo ya estaba confirmado.");
        }

        await SendEmailConfirmationAsync(user, cancellationToken);
        return new EmailConfirmationResponse(
            "Se envió nuevamente el correo de confirmación.");
    }

    public async Task<AuthResponse> LoginAsync(
        LoginRequest request,
        string? ipAddress,
        CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
        {
            throw new UnauthorizedException("Correo o contraseña inválidos.");
        }

        if (!user.EmailConfirmed)
        {
            throw new UnauthorizedException(
                "Debes confirmar tu correo antes de iniciar sesión.");
        }

        return await CreateAuthResponseAsync(user, ipAddress, cancellationToken);
    }

    public async Task<AuthResponse> RefreshAsync(
        RefreshRequest request,
        string? ipAddress,
        CancellationToken cancellationToken)
    {
        var suppliedHash = HashToken(request.RefreshToken);
        var existingToken = await authRepository.GetActiveRefreshTokenAsync(suppliedHash, cancellationToken);
        if (existingToken is null)
        {
            throw new UnauthorizedException("El refresh token no es válido o expiró.");
        }

        var user = await userManager.FindByIdAsync(existingToken.UserId);
        if (user is null)
        {
            throw new UnauthorizedException("El usuario del refresh token no existe.");
        }

        if (!user.EmailConfirmed)
        {
            throw new UnauthorizedException(
                "Debes confirmar tu correo antes de renovar la sesión.");
        }

        var rawRefreshToken = GenerateRefreshToken();
        var newRefreshTokenHash = HashToken(rawRefreshToken);
        await authRepository.RevokeRefreshTokenAsync(existingToken, newRefreshTokenHash, cancellationToken);

        var refreshToken = await CreateRefreshTokenAsync(user.Id, rawRefreshToken, ipAddress, cancellationToken);
        await authRepository.AddRefreshTokenAsync(refreshToken, cancellationToken);

        var (accessToken, accessExpiresAt) = await CreateJwtAsync(user);
        return new AuthResponse(
            accessToken,
            accessExpiresAt,
            rawRefreshToken,
            refreshToken.ExpiresAt);
    }

    public async Task CreateAdminAsync(
        CreateAdminRequest request,
        CancellationToken cancellationToken)
    {
        if (!string.Equals(request.Password, request.ConfirmPassword, StringComparison.Ordinal))
        {
            throw new ConflictException("La contraseña y su confirmación no coinciden.");
        }

        var email = request.Email.Trim();
        if (await userManager.FindByEmailAsync(email) is not null)
        {
            throw new ConflictException("Ya existe una cuenta con ese correo.");
        }

        var user = new User
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            throw new ConflictException(string.Join(" ", result.Errors.Select(error => error.Description)));
        }

        await EnsureRoleAsync(AdminRole);
        var roleResult = await userManager.AddToRoleAsync(user, AdminRole);
        if (!roleResult.Succeeded)
        {
            throw new ConflictException(string.Join(" ", roleResult.Errors.Select(error => error.Description)));
        }
    }

    private async Task<AuthResponse> CreateAuthResponseAsync(
        User user,
        string? ipAddress,
        CancellationToken cancellationToken)
    {
        var rawRefreshToken = GenerateRefreshToken();
        var refreshToken = await CreateRefreshTokenAsync(user.Id, rawRefreshToken, ipAddress, cancellationToken);
        await authRepository.AddRefreshTokenAsync(refreshToken, cancellationToken);

        var (accessToken, accessExpiresAt) = await CreateJwtAsync(user);
        return new AuthResponse(
            accessToken,
            accessExpiresAt,
            rawRefreshToken,
            refreshToken.ExpiresAt);
    }

    private async Task<RefreshToken> CreateRefreshTokenAsync(
        string userId,
        string rawToken,
        string? ipAddress,
        CancellationToken cancellationToken)
    {
        var expirationDays = configuration.GetValue(
            "Jwt:RefreshTokenExpirationDays",
            7);

        return await Task.FromResult(new RefreshToken
        {
            UserId = userId,
            TokenHash = HashToken(rawToken),
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(expirationDays),
            CreatedByIp = ipAddress
        });
    }

    private async Task<(string Token, DateTime ExpiresAt)> CreateJwtAsync(User user)
    {
        var key = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key no está configurado.");
        var issuer = configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException("Jwt:Issuer no está configurado.");
        var audience = configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException("Jwt:Audience no está configurado.");
        var expirationMinutes = configuration.GetValue("Jwt:ExpirationMinutes", 60);
        var expiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes);

        var roles = await userManager.GetRolesAsync(user);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.Email ?? string.Empty)
        };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }

    private async Task SendEmailConfirmationAsync(
        User user,
        CancellationToken cancellationToken)
    {
        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var publicBaseUrl = configuration["Smtp:PublicBaseUrl"]?.TrimEnd('/');
        var host = configuration["Smtp:Host"];
        var port = configuration.GetValue("Smtp:Port", 587);
        var fromEmail = configuration["Smtp:FromEmail"];
        var fromName = configuration["Smtp:FromName"] ?? "barberApp";
        var username = configuration["Smtp:Username"];
        var password = configuration["Smtp:Password"];

        if (string.IsNullOrWhiteSpace(publicBaseUrl)
            || string.IsNullOrWhiteSpace(host)
            || string.IsNullOrWhiteSpace(fromEmail))
        {
            throw new InvalidOperationException(
                "La configuración SMTP no está completa.");
        }

        var confirmationUrl =
            $"{publicBaseUrl}/api/auth/confirm-email"
            + $"?userId={Uri.EscapeDataString(user.Id)}"
            + $"&token={Uri.EscapeDataString(token)}";

        using var message = new MailMessage
        {
            From = new MailAddress(fromEmail, fromName),
            Subject = "Confirma tu correo en barberApp",
            Body =
                "<p>Hola,</p>"
                + "<p>Confirma tu correo para activar tu cuenta en barberApp.</p>"
                + $"<p><a href=\"{System.Net.WebUtility.HtmlEncode(confirmationUrl)}\">Haz clic aquí</a></p>"
                + "<p>Si tú no creaste esta cuenta, puedes ignorar este correo.</p>",
            IsBodyHtml = true
        };
        message.To.Add(user.Email ?? string.Empty);

        using var smtp = new SmtpClient(host, port)
        {
            EnableSsl = configuration.GetValue("Smtp:EnableSsl", true)
        };

        if (!string.IsNullOrWhiteSpace(username))
        {
            smtp.Credentials = new NetworkCredential(username, password);
        }

        try
        {
            await smtp.SendMailAsync(message, cancellationToken);
        }
        catch (SmtpException exception)
        {
            logger.LogWarning(
                "SMTP rejected the confirmation email. Status: {StatusCode}; Host: {Host}",
                exception.StatusCode,
                host);
            throw new ConflictException(
                "No fue posible enviar el correo de confirmación.");
        }
    }

    private async Task EnsureRoleAsync(string roleName)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
            if (!roleResult.Succeeded)
            {
                throw new ConflictException(
                    string.Join(" ", roleResult.Errors.Select(error => error.Description)));
            }
        }
    }

    private static string GenerateRefreshToken()
    {
        return Convert.ToHexString(RandomNumberGenerator.GetBytes(64)).ToLowerInvariant();
    }

    private static string HashToken(string token)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToBase64String(hash);
    }
}
