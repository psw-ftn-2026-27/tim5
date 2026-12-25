using Identity.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Identity.Infrastructure;

internal sealed class IdentityModuleInitializer : IHostedService
{
    internal static readonly string[] Roles = ["administrator", "explorer"];

    private const string DemoPassword = "Password1!";

    private const string AdministratorRole = "administrator";
    private const string AdministratorUsername = "administrator";

    private static readonly (Guid Id, string Email, string Username, string Role)[] DemoUsers =
    [
        (Guid.Parse("10000000-0000-0000-0000-000000000001"), "admin1@explorer.dev", "admin1", "administrator"),
        (Guid.Parse("10000000-0000-0000-0000-000000000002"), "admin2@explorer.dev", "admin2", "administrator"),
        (Guid.Parse("20000000-0000-0000-0000-000000000001"), "explorer1@explorer.dev", "explorer1", "explorer"),
        (Guid.Parse("20000000-0000-0000-0000-000000000002"), "explorer2@explorer.dev", "explorer2", "explorer"),
        (Guid.Parse("20000000-0000-0000-0000-000000000003"), "explorer3@explorer.dev", "explorer3", "explorer")
    ];

    private readonly IServiceProvider _serviceProvider;
    private readonly IHostEnvironment _environment;
    private readonly AdminSettings _adminSettings;
    private readonly DemoContentSettings _demoContentSettings;

    public IdentityModuleInitializer(IServiceProvider serviceProvider, IHostEnvironment environment, IOptions<AdminSettings> adminSettings, IOptions<DemoContentSettings> demoContentSettings)
    {
        _serviceProvider = serviceProvider;
        _environment = environment;
        _adminSettings = adminSettings.Value;
        _demoContentSettings = demoContentSettings.Value;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<IdentityModuleDbContext>();
        await dbContext.Database.MigrateAsync();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
            }
        }

        if (_environment.IsDevelopment() && !await dbContext.Users.AnyAsync())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            foreach (var (id, email, username, role) in DemoUsers)
            {
                var user = new ApplicationUser { Id = id, UserName = username, Email = email };
                await userManager.CreateAsync(user, DemoPassword);
                await userManager.AddToRoleAsync(user, role);
            }
        }

        if (_environment.IsProduction())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            if (_demoContentSettings.Enabled && !await dbContext.Users.AnyAsync())
            {
                await CreateDemoExplorersAsync(userManager);
            }
            await CreateAdministratorIfNoneExistsAsync(userManager);
        }
    }

    // A server with demo content gets only the demo explorers, whose content the other modules
    // seed, and with the password from the secret settings instead of the development one. The
    // demo administrators are left out: the server's administrator comes from the Admin settings.
    private async Task CreateDemoExplorersAsync(UserManager<ApplicationUser> userManager)
    {
        if (string.IsNullOrWhiteSpace(_demoContentSettings.Password))
        {
            throw new InvalidOperationException("DemoContent:Enabled is set but the setting DemoContent:Password is not.");
        }

        foreach (var (id, email, username, role) in DemoUsers.Where(demoUser => demoUser.Role == "explorer"))
        {
            var explorer = new ApplicationUser { Id = id, UserName = username, Email = email };
            var created = await userManager.CreateAsync(explorer, _demoContentSettings.Password);
            if (!created.Succeeded)
            {
                var errors = string.Join(" ", created.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"The demo explorer {username} could not be created: {errors}");
            }
            await userManager.AddToRoleAsync(explorer, role);
        }
    }

    // A server starts without development users, so the first administrator comes from the secret
    // settings. An existing administrator is never changed; if there is none and the settings
    // are missing, the start fails rather than leaving an application nobody can administer.
    private async Task CreateAdministratorIfNoneExistsAsync(UserManager<ApplicationUser> userManager)
    {
        var administrators = await userManager.GetUsersInRoleAsync(AdministratorRole);
        if (administrators.Count > 0)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(_adminSettings.Email))
        {
            throw new InvalidOperationException("No administrator exists and the setting Admin:Email is not set.");
        }
        if (string.IsNullOrWhiteSpace(_adminSettings.Password))
        {
            throw new InvalidOperationException("No administrator exists and the setting Admin:Password is not set.");
        }

        var administrator = new ApplicationUser { UserName = AdministratorUsername, Email = _adminSettings.Email };
        var created = await userManager.CreateAsync(administrator, _adminSettings.Password);
        if (!created.Succeeded)
        {
            var errors = string.Join(" ", created.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"The administrator from the Admin settings could not be created: {errors}");
        }
        await userManager.AddToRoleAsync(administrator, AdministratorRole);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
