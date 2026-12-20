using Shared.Mail.Core.MailDelivery;

namespace Shared.Mail.Tests.Integration;

// The mail server is an out-of-process dependency without a test instance, so the factory replaces
// it with this double (see backend/AGENTS.md, Testing); it records each mail instead of sending it.
public sealed class RecordingMailServer : IMailServer
{
    private readonly RecordedMails _mails;

    public RecordingMailServer(RecordedMails mails)
    {
        _mails = mails;
    }

    public Task SendAsync(string toAddress, string subject, string body)
    {
        _mails.Sent.Add(new SentMail(toAddress, subject, body));
        return Task.CompletedTask;
    }
}

// Cleared by the base class before every test, the same way Reseed restores the database.
public sealed class RecordedMails
{
    public List<SentMail> Sent { get; } = [];
}

public sealed record SentMail(string ToAddress, string Subject, string Body);
