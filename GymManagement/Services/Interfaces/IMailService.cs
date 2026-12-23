using GymManagement.MailHelper;

namespace GymManagement.Services.Interfaces;

public interface IMailService
{
    Task SendEmailAsync(Email email, CancellationToken ct);
}
