namespace Shared.Mail.Core.MailDemo;

// Data holds a value for each placeholder of the demo template: teamName and meetingTime.
public sealed record DemoMailDto(List<Guid> RecipientIds, Dictionary<string, string> Data);
