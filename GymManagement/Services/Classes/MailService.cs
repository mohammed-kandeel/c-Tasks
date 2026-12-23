using GymManagement.MailHelper;
using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using IMailService = GymManagement.Services.Interfaces.IMailService;
namespace GymManagement.Services.Classes;

public class MailService : IMailService
{
    private readonly MailSettings _settings;

    /*
    IOptions gives us the values bound from appsettings
    T -- > MailSettings -- > Value[THE OBJECT FILLED FROM THE MAILSETTINGS SECTION]
    */
    public MailService(IOptions<MailSettings> options)
    {
        _settings = options.Value;
    }

    public async Task SendEmailAsync(Email email, CancellationToken ct)
    {
        var mail = new MimeMessage
        {
            Subject = email.Subject
        };
        //sender , displayName
        mail.From.Add(new MailboxAddress(_settings.DisplayName, _settings.Email));
        // receiver
        mail.To.Add(MailboxAddress.Parse(email.To));
        // i do not have or use name of receiver
        //mail.To.Add(new MailboxAddress("GymUser", _settings.Email));

        mail.Body = new TextPart("html")
        {
            Text = email.Body
        };

        using var smtp = new SmtpClient();

        await smtp.ConnectAsync(_settings.Host, _settings.Port, MailKit.Security.SecureSocketOptions.StartTls, ct);

        //Login to the email server
        await smtp.AuthenticateAsync(_settings.Email, _settings.Password, ct);

        await smtp.SendAsync(mail, ct);
    }
}
