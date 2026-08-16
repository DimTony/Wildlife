using System.Net;
using System.Net.Mail;
using Application.Interfaces;
using Application.Options;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services;

public class GmailService : IEmailService
{
    private readonly EmailOptions _options;

    public GmailService(
        IOptions<EmailOptions> options)
    {
        _options = options.Value;
    }

    public async Task SendEmail(
        string to,
        string subject,
        string htmlBody,
        CancellationToken cancellationToken = default)
    {
        using var client = new SmtpClient(
            _options.GmailHost,
            int.Parse(_options.GmailPort))
        {
            Credentials = new NetworkCredential(
                _options.GmailUsername,
                _options.GmailPassword),

            EnableSsl = true
        };

        using var message = new MailMessage
        {
            From = new MailAddress(
                _options.GmailFromEmail,
                _options.GmailFromName),

            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true
        };

        message.To.Add(to);

        await client.SendMailAsync(message, cancellationToken);
    }
}