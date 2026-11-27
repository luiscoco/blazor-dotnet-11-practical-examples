using Microsoft.AspNetCore.Identity;
using System.Net;
using System.Net.Mail;

namespace Example.Components.Account;
public sealed class SmtpEmailSender(IConfiguration config) : IEmailSender<Example.Data.ApplicationUser>
{
    private async Task Send(string email, string subject, string body)
    {
        var host = config["Smtp:Host"] ?? throw new InvalidOperationException("Configure real SMTP settings using user-secrets.");
        using var client = new SmtpClient(host, config.GetValue<int?>("Smtp:Port") ?? 587)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(config["Smtp:Username"], config["Smtp:Password"])
        };
        using var mail = new MailMessage(config["Smtp:From"] ?? throw new InvalidOperationException("Configure Smtp:From"), email, subject, body)
        {
            IsBodyHtml = true
        };
        await client.SendMailAsync(mail);
    }

    public Task SendConfirmationLinkAsync(Example.Data.ApplicationUser user, string email, string link) => Send(email, "Confirm your workshop account", $"<a href='{link}'>Confirm email</a>");
    public Task SendPasswordResetLinkAsync(Example.Data.ApplicationUser user, string email, string link) => Send(email, "Reset your password", $"<a href='{link}'>Reset password</a>");
    public Task SendPasswordResetCodeAsync(Example.Data.ApplicationUser user, string email, string code) => Send(email, "Password reset code", System.Net.WebUtility.HtmlEncode(code));
}
