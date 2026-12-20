namespace Shared.Mail.Core.MailDemo;

public sealed class MailDemoQueries
{
    private const int UserLimit = 50;

    private readonly IDemoUserDirectory _userDirectory;

    public MailDemoQueries(IDemoUserDirectory userDirectory)
    {
        _userDirectory = userDirectory;
    }

    public Task<List<DemoUserDto>> GetDemoUsersAsync()
    {
        return _userDirectory.GetUsersAsync(UserLimit);
    }
}
