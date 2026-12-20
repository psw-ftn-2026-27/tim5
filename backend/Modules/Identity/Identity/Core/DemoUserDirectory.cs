using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shared.Mail.Core.MailDemo;

namespace Identity.Core;

// The mail demo page's port to the list of users. It is not part of IIdentityApi, because no module needs it.
internal sealed class DemoUserDirectory : IDemoUserDirectory
{
    private readonly UserManager<ApplicationUser> _userManager;

    public DemoUserDirectory(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<List<DemoUserDto>> GetUsersAsync(int limit)
    {
        return await _userManager.Users
            .OrderBy(user => user.UserName)
            .Take(limit)
            .Select(user => new DemoUserDto(user.Id, user.UserName!))
            .ToListAsync();
    }
}
