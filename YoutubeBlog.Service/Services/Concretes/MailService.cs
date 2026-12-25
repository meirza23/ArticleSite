using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using YoutubeBlog.Service.Helpers.Mails;
using YoutubeBlog.Service.Services.Abstractions;

namespace YoutubeBlog.Service.Services.Concretes
{
    public class MailService : IMailService
    {
        private readonly MailSettings settings;

        public MailService(IOptions<MailSettings> options)
                {
            settings = options.Value;
        }
        public async Task SendAsync(string to, string subject, string htmlBody)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("ArticleBlog", settings.Email));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;
            message.Body = new TextPart("html") { Text = htmlBody };

            using var client = new SmtpClient();
            client.CheckCertificateRevocation = false;
            await client.ConnectAsync(settings.Host, settings.Port,SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(settings.Email,settings.Password);
            await client.SendAsync(new MailKit.SendRequest(message));
            await client.DisconnectAsync(true);
        }
    }
}
