namespace Shared.Domain.Mail;

// The subject and body of a mail template with every placeholder filled in.
public sealed record RenderedMail(string Subject, string Body);
