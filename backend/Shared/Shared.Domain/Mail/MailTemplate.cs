using System.Text.RegularExpressions;
using Shared.Domain.Exceptions;

namespace Shared.Domain.Mail;

// A mail written by a module as a subject and a body with placeholders such as {teamName},
// filled with the module's data when the mail is rendered.
public sealed record MailTemplate
{
    private static readonly Regex Placeholder = new(@"\{(\w+)\}");

    public string Subject { get; }
    public string Body { get; }

    public MailTemplate(string subject, string body)
    {
        if (string.IsNullOrWhiteSpace(subject))
        {
            throw new DomainException("A mail template requires a subject.");
        }
        if (string.IsNullOrWhiteSpace(body))
        {
            throw new DomainException("A mail template requires a body.");
        }

        Subject = subject;
        Body = body;
    }

    // A placeholder whose value is missing or blank is not filled; the whole mail is rejected instead.
    public RenderedMail Render(IReadOnlyDictionary<string, string> data)
    {
        var placeholders = Placeholder.Matches(Subject + Body).Select(match => match.Groups[1].Value);
        foreach (var name in placeholders)
        {
            if (!data.TryGetValue(name, out var value) || string.IsNullOrWhiteSpace(value))
            {
                throw new DomainException($"The mail template requires a value for {{{name}}}.");
            }
        }

        return new RenderedMail(Fill(Subject, data), Fill(Body, data));
    }

    private static string Fill(string text, IReadOnlyDictionary<string, string> data)
    {
        return Placeholder.Replace(text, match => data[match.Groups[1].Value]);
    }
}
