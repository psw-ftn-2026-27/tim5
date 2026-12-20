using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shared.Mail.Core.MailDelivery;

namespace Identity.Core;

// The mail service's port to the user's address. It is not part of IIdentityApi, so no module sees an address.
internal sealed class UserEmailDirectory : IUserEmailDirectory
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserEmailDirectory(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<string?> GetEmailAsync(Guid userId)
    {
        return await _userManager.Users
            .Where(user => user.Id == userId)
            .Select(user => user.Email)
            .SingleOrDefaultAsync();
    }
}
