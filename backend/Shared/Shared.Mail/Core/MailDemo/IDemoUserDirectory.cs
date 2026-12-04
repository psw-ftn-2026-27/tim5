namespace Shared.Mail.Core.MailDemo;

// Declared here and implemented in the Identity project, so the demo page can list users to pick
// recipients from. It returns usernames only, never addresses, and IIdentityApi stays unchanged.
public interface IDemoUserDirectory
{
    Task<List<DemoUserDto>> GetUsersAsync(int limit);
}
