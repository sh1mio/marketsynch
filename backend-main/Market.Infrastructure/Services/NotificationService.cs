using Market.Domain.Abstractions.Services;
using System.Net;
using System.Net.Mail;

namespace Market.Infrastructure.Services;

public class EmailSender : IEmailSender
{
    public async Task SendEmailAsync(string email, string subject, string message)
    {
        var senderMail = "s.t.a.r.t.s.e.v.it@yandex.ru";
        var password = "xnkflnvvfgqthnxm";

        var client = new SmtpClient("smtp.yandex.ru", 587)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(senderMail, password)
        };

        var mailMessage = new MailMessage(senderMail,email,subject,message)
        {
            IsBodyHtml = true
        };
        await client.SendMailAsync(mailMessage);
    }
}
