using Application.Interfaces;
using System.Net;

namespace Infrastructure.Services;

public sealed class EmailTemplateFactory : IEmailTemplateFactory
{
    public string RenderAdminPasswordSetupEmail(
        string firstName,
        string setupUrl)
    {
        var safeFirstName = WebUtility.HtmlEncode(firstName);
        var safeSetupUrl = WebUtility.HtmlEncode(setupUrl);

        return $"""
            <!DOCTYPE html>
            <html lang="en">
            <head>
                <meta charset="UTF-8">
                <meta name="viewport" content="width=device-width, initial-scale=1.0">
                <title>Set up your password</title>
            </head>

            <body style="margin:0;padding:0;background-color:#f4f4f5;font-family:Arial,Helvetica,sans-serif;">
                <table width="100%" cellpadding="0" cellspacing="0" role="presentation">
                    <tr>
                        <td align="center" style="padding:40px 20px;">
                            <table width="600" cellpadding="0" cellspacing="0"
                                   role="presentation"
                                   style="width:100%;max-width:600px;background:#ffffff;">

                                <tr>
                                    <td style="padding:40px;">

                                        <h1 style="margin:0 0 24px;color:#111827;font-size:24px;font-weight:600;">
                                            Set up your password
                                        </h1>

                                        <p style="margin:0 0 16px;font-size:16px;line-height:1.6;color:#374151;">
                                            Hi {safeFirstName},
                                        </p>

                                        <p style="margin:0 0 16px;font-size:16px;line-height:1.6;color:#374151;">
                                            Your administrator account has been created. Before you can sign in,
                                            you'll need to set a new password.
                                        </p>

                                        <p style="margin:0 0 28px;font-size:16px;line-height:1.6;color:#374151;">
                                            Use the button below to choose your password.
                                        </p>

                                        <table cellpadding="0" cellspacing="0" role="presentation">
                                            <tr>
                                                <td style="border-radius:6px;background-color:#111827;">
                                                    <a href="{safeSetupUrl}"
                                                       style="display:inline-block;padding:12px 22px;
                                                              color:#ffffff;text-decoration:none;
                                                              font-size:15px;font-weight:600;">
                                                        Set my password
                                                    </a>
                                                </td>
                                            </tr>
                                        </table>

                                        <p style="margin:28px 0 0;font-size:14px;line-height:1.6;color:#6b7280;">
                                            If you didn't expect this email, you can safely ignore it.
                                        </p>

                                        <p style="margin:24px 0 0;color:#374151;font-size:15px;line-height:1.6;">
                                            Thanks,<br>
                                            <strong>Our Service Team</strong>
                                        </p>

                                    </td>
                                </tr>

                            </table>
                        </td>
                    </tr>
                </table>
            </body>
            </html>
            """;
    }

    public string RenderUserInvitationEmail(string inviteUrl)
    {
        var safeInviteUrl = WebUtility.HtmlEncode(inviteUrl);

        return $"""
        <!DOCTYPE html>
        <html lang="en">
        <head>
            <meta charset="UTF-8">
            <meta name="viewport" content="width=device-width, initial-scale=1.0">
            <title>You're invited to join Wildlife</title>
        </head>

        <body style="margin:0;padding:0;background-color:#f4f4f5;font-family:Arial,Helvetica,sans-serif;">
            <table width="100%" cellpadding="0" cellspacing="0" role="presentation">
                <tr>
                    <td align="center" style="padding:40px 20px;">
                        <table width="600" cellpadding="0" cellspacing="0"
                               role="presentation"
                               style="width:100%;max-width:600px;background:#ffffff;">

                            <tr>
                                <td style="padding:40px;">

                                    <h1 style="margin:0 0 24px;color:#111827;font-size:24px;font-weight:600;">
                                        You're invited to join Wildlife
                                    </h1>

                                    <p style="margin:0 0 16px;font-size:16px;line-height:1.6;color:#374151;">
                                        You've been invited to join Wildlife.
                                    </p>

                                    <p style="margin:0 0 28px;font-size:16px;line-height:1.6;color:#374151;">
                                        Click the button below to accept your invitation and set up your account.
                                    </p>

                                    <table cellpadding="0" cellspacing="0" role="presentation">
                                        <tr>
                                            <td style="border-radius:6px;background-color:#111827;">
                                                <a href="{safeInviteUrl}"
                                                   style="display:inline-block;padding:12px 22px;
                                                          color:#ffffff;text-decoration:none;
                                                          font-size:15px;font-weight:600;">
                                                    Accept invitation
                                                </a>
                                            </td>
                                        </tr>
                                    </table>

                                    <p style="margin:28px 0 0;font-size:14px;line-height:1.6;color:#6b7280;">
                                        This invitation is valid for a limited time. If you weren't expecting
                                        this invitation, you can safely ignore this email.
                                    </p>

                                    <p style="margin:24px 0 0;color:#374151;font-size:15px;line-height:1.6;">
                                        Thanks,<br>
                                        <strong>Wildlife Team</strong>
                                    </p>

                                </td>
                            </tr>

                        </table>
                    </td>
                </tr>
            </table>
        </body>
        </html>
        """;
    }

    public string RenderWelcomeEmail(string firstName, string email)
    {
        return $"""
            <!DOCTYPE html>
            <html lang="en">
            <head>
                <meta charset="UTF-8">
                <meta name="viewport" content="width=device-width, initial-scale=1.0">
                <title>Welcome</title>
            </head>
            <body style="margin:0;padding:0;background-color:#f4f4f5;font-family:Arial,sans-serif;">
                <table width="100%" cellpadding="0" cellspacing="0" role="presentation">
                    <tr>
                        <td align="center" style="padding:40px 20px;">
                            <table width="600" cellpadding="0" cellspacing="0"
                                   role="presentation"
                                   style="max-width:600px;background:#ffffff;border-radius:8px;overflow:hidden;">

                                <tr>
                                    <td style="padding:40px;">
                                        <h1 style="margin:0 0 20px;color:#111827;">
                                            Welcome, {System.Net.WebUtility.HtmlEncode(firstName)}!
                                        </h1>

                                        <p style="font-size:16px;line-height:1.6;color:#374151;">
                                            Welcome to Our Service! We're excited to have you with us.
                                        </p>

                                        <p style="font-size:16px;line-height:1.6;color:#374151;">
                                            Your account has been successfully created using
                                            <strong>{System.Net.WebUtility.HtmlEncode(email)}</strong>.
                                        </p>

                                        <p style="font-size:16px;line-height:1.6;color:#374151;">
                                            We look forward to having you with us.
                                        </p>

                                        <p style="margin-top:30px;color:#374151;">
                                            Thanks,<br>
                                            <strong>Our Service Team</strong>
                                        </p>
                                    </td>
                                </tr>

                            </table>
                        </td>
                    </tr>
                </table>
            </body>
            </html>
            """;
    }
}