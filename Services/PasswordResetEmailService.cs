using System.Net;
using System.Net.Mail;

namespace TaskManager.Api.Services;

public sealed class PasswordResetEmailService(IConfiguration configuration)
{
    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(configuration["Smtp:Host"]) &&
        !string.IsNullOrWhiteSpace(configuration["Smtp:FromEmail"]);

    public async Task SendResetLinkAsync(string email, string resetUrl, CancellationToken cancellationToken)
    {
        var host = configuration["Smtp:Host"];
        var from = configuration["Smtp:FromEmail"];
        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from))
        {
            throw new InvalidOperationException("SMTP is not configured.");
        }

        using var message = new MailMessage
        {
            From = new MailAddress(from, configuration["Smtp:FromName"] ?? "Task Manager"),
            Subject = "Reset your Task Manager password",
            Body = $"Use this one-time link within 30 minutes to reset your password:\n\n{resetUrl}\n\nIf you did not request this, you can ignore this email.",
            IsBodyHtml = false
        };
        message.To.Add(email);

        using var client = new SmtpClient(host, configuration.GetValue("Smtp:Port", 587))
        {
            EnableSsl = configuration.GetValue("Smtp:EnableSsl", true),
            Credentials = new NetworkCredential(configuration["Smtp:Username"], configuration["Smtp:Password"])
        };
        cancellationToken.ThrowIfCancellationRequested();
        await client.SendMailAsync(message, cancellationToken);
    }
}