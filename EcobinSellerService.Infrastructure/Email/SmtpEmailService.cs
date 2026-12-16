using EcobinSellerService.Application.Interfaces.EmailInterfaces;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MailKit;
using EcobinSellerService.Infrastructure.Email.Templates;
using EcobinSellerService.Domain.Enums;

namespace EcobinSellerService.Infrastructure.Email;

public class SmtpEmailService : IEmailService
{
    private readonly EmailSettings _settings;

    public SmtpEmailService(IOptions<EmailSettings> settings)
    {
        _settings = settings.Value;
    }

    public async Task SendUserStatusUpdateAsync(
        string to,
        string userName,
        UserStatus previousStatus,
        UserStatus newStatus,
        CancellationToken cancellationToken = default)
    {
        var message = new MimeMessage();

        message.From.Add(new MailboxAddress(
            _settings.FromName,
            _settings.FromEmail));

        message.To.Add(MailboxAddress.Parse(to));

        message.Subject = $"Ecobin Account Status Update - {newStatus}";

        var body = UserStatusEmailTemplate.Generate(
            userName,
            previousStatus,
            newStatus);

        message.Body = new BodyBuilder
        {
            HtmlBody = body
        }.ToMessageBody();

        using var client = new SmtpClient();

        await client.ConnectAsync(
            _settings.Host,
            _settings.Port,
            SecureSocketOptions.StartTls,
            cancellationToken);

        await client.AuthenticateAsync(
            _settings.Username,
            _settings.Password,
            cancellationToken);

        await client.SendAsync(message, cancellationToken);

        await client.DisconnectAsync(true, cancellationToken);
    }
}