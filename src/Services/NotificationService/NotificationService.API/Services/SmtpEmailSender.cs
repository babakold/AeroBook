using MailKit.Net.Smtp;
using MimeKit;
using NotificationService.API.Services.Interfaces;

namespace NotificationService.API.Services;

public sealed class SmtpEmailSender(IConfiguration cfg) : IEmailSender
{
    public async Task SendAsync(string to, string subject, string htmlBody, CancellationToken ct = default)
    {
        var host = cfg["Smtp:Host"]!;
        var port = int.Parse(cfg["Smtp:Port"] ?? "587");
        var user = cfg["Smtp:User"];
        var pass = cfg["Smtp:Pass"];
        var from = cfg["Smtp:From"] ?? "no-reply@example.com";

        var msg = new MimeMessage();
        msg.From.Add(MailboxAddress.Parse(from));
        msg.To.Add(MailboxAddress.Parse(to));
        msg.Subject = subject;

        var body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();
        msg.Body = body;

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(host, port, MailKit.Security.SecureSocketOptions.StartTls, ct);
        if (!string.IsNullOrWhiteSpace(user)) await smtp.AuthenticateAsync(user, pass, ct);
        await smtp.SendAsync(msg, ct);
        await smtp.DisconnectAsync(true, ct);
    }
}
