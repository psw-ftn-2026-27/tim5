namespace Shared.Mail.Core.MailDelivery;

// Declared here and implemented in the Identity project, so the mail service reads a user's address
// while no module ever sees one: IIdentityApi deliberately has no email member.
public interface IUserEmailDirectory
{
    Task<string?> GetEmailAsync(Guid userId);
}
