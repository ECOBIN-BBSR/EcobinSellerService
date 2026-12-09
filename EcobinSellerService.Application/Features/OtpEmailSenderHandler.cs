
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using EcobinSellerService.Domain.Enums;
using Microsoft.Extensions.Configuration;
using Resend;

namespace EcobinSellerService.Infrastructure.Services;

public class OtpEmailSenderHandler : IOtpEmailSenderHandler
{
    private readonly IResend _resend;
    private readonly IConfiguration _configuration;

    public OtpEmailSenderHandler(
        IResend resend,
        IConfiguration configuration)
    {
        _resend = resend;
        _configuration = configuration;
    }

    public async Task SendOtpAsync(
        string email,
        string otp,
        OtpPurpose purpose,
        CancellationToken cancellationToken = default)
    {
        var fromEmail = _configuration["Resend:FromEmail"]
            ?? throw new InvalidOperationException(
                "Resend FromEmail is not configured.");

        var fromName = _configuration["Resend:FromName"] ?? "Ecobin";

        var subject = purpose switch
        {
            OtpPurpose.Registration => "Verify your Ecobin account",
            OtpPurpose.Login => "Your Ecobin login verification code",
            _ => throw new ArgumentOutOfRangeException(nameof(purpose))
        };

        var message = new EmailMessage
        {
            From = $"{fromName} <{fromEmail}>",
            Subject = subject,
            HtmlBody = $"""
                <div style="font-family: Arial, sans-serif;">
                    <h2>Ecobin verification</h2>
                    <p>Your verification code is:</p>
                    <h1 style="letter-spacing: 6px;">{otp}</h1>
                    <p>This code expires in 5 minutes.</p>
                    <p>If you did not request this code, please ignore this email.</p>
                </div>
                """
        };

        message.To.Add(email);

        await _resend.EmailSendAsync(message);
    }
}
