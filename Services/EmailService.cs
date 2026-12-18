using System.Net;
using System.Net.Mail;
using BarberApi.Exceptions;

namespace BarberApi.Services;

public sealed class EmailService(
    IConfiguration configuration,
    ILogger<EmailService> logger) : IEmailService
{
    public async Task SendAsync(
        string recipientEmail,
        string subject,
        string htmlBody,
        CancellationToken cancellationToken)
    {
        var host = configuration["Smtp:Host"];
        var port = configuration.GetValue("Smtp:Port", 587);
        var fromEmail = configuration["Smtp:FromEmail"];
        var fromName = configuration["Smtp:FromName"] ?? "barberApp";
        var username = configuration["Smtp:Username"];
        var password = configuration["Smtp:Password"];

        if (string.IsNullOrWhiteSpace(host)
            || string.IsNullOrWhiteSpace(fromEmail)
            || string.IsNullOrWhiteSpace(recipientEmail))
        {
            throw new InvalidOperationException(
                "La configuración SMTP o el destinatario no están completos.");
        }

        using var message = new MailMessage
        {
            From = new MailAddress(fromEmail, fromName),
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true
        };
        message.To.Add(recipientEmail);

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
                "SMTP rejected an email. Status: {StatusCode}; Host: {Host}",
                exception.StatusCode,
                host);
            throw new ConflictException(
                "No fue posible enviar el correo.");
        }
    }
}
