using Microsoft.Extensions.Logging;

namespace Interview.Infrastructure.Email;

public interface IEmailSender { Task SendAsync(string to, string subject, string html, CancellationToken ct); }
public class ConsoleEmailSender : IEmailSender
{
    private readonly ILogger<ConsoleEmailSender> _log;
    public ConsoleEmailSender(ILogger<ConsoleEmailSender> log) => _log = log;
    public Task SendAsync(string to, string subject, string html, CancellationToken ct)
    {
        _log.LogInformation("EMAIL -> {To}\nSUBJECT: {Subject}\nBODY:\n{Html}", to, subject, html);
        return Task.CompletedTask;
    }
}
