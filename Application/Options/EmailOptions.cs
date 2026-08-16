using Domain.Enums;

namespace Application.Options;

public class EmailOptions
{
    public const string SectionName = "Email";

    public EmailProvider Provider { get; set; }

    // Gmail
    public string GmailFromEmail { get; set; } = string.Empty;
    public string GmailFromName { get; set; } = string.Empty;
    public string GmailHost { get; set; } = "smtp.gmail.com";
    public string GmailPort { get; set; } = "587";
    public string GmailUsername { get; set; } = string.Empty;
    public string GmailPassword { get; set; } = string.Empty;

    // SendGrid
    public string SendGridApiKey { get; set; } = string.Empty;
    public string SendGridFromEmail { get; set; } = string.Empty;
    public string SendGridFromName { get; set; } = string.Empty;
    public string SendGridHost { get; set; } = "smtp.sendgrid.net";
    public string SendGridPort { get; set; } = "587";
    public string SendGridUsername { get; set; } = string.Empty;
    public string SendGridPassword { get; set; } = string.Empty;
}