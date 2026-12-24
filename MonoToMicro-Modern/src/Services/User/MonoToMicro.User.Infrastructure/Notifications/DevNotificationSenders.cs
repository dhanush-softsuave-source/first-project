using Microsoft.Extensions.Logging;
using MonoToMicro.User.Application.Interfaces;

namespace MonoToMicro.User.Infrastructure.Notifications;

public class DevEmailSender(ILogger<DevEmailSender> logger) : IEmailSender
{
    public Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken ct = default)
    {
        logger.LogInformation("[DEV EMAIL] To={To} Subject={Subject} Body={Body}", toEmail, subject, htmlBody);
        return Task.CompletedTask;
    }
}

public class DevSmsSender(ILogger<DevSmsSender> logger) : ISmsSender
{
    public Task SendAsync(string phoneNumber, string message, CancellationToken ct = default)
    {
        logger.LogInformation("[DEV SMS] To={Phone} Message={Message}", phoneNumber, message);
        return Task.CompletedTask;
    }
}
