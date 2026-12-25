using FluentAssertions;
using Identity.Core;
using Microsoft.AspNetCore.Identity;
using Identity.Infrastructure;
using Identity.Tests.Integration.Seeds;
using Xunit;

namespace Identity.Tests.Integration;

public sealed class IdentityStartupTests : BaseIntegrationTest
{
    private static readonly Dictionary<string, string?> AdminSettings = new()
    {
        ["Admin:Email"] = "server-admin@test.com",
        ["Admin:Password"] = "ServerSecret1!"
    };

    public IdentityStartupTests(IdentityApiFactory factory) : base(factory) { }

    [Fact]
    public void Server_without_an_administrator_starts_with_exactly_one_administrator_from_the_settings()
    {
        Factory.StartInProduction(AdminSettings);

        using var assertContext = Factory.CreateContext<IdentityModuleDbContext>();
        var administratorEmails = assertContext.UserRoles
            .Where(userRole => userRole.RoleId == RoleSeed.Administrator.Id)
            .Join(assertContext.Users, userRole => userRole.UserId, user => user.Id, (userRole, user) => user.Email)
            .ToList();
        administratorEmails.Should().Equal("server-admin@test.com");
    }

    [Fact]
    public void Restarting_the_server_leaves_an_existing_administrator_and_their_changed_password_as_they_are()
    {
        Factory.Reseed<IdentityModuleDbContext>(IdentitySeed.WithAdministrator);
        using var arrangeContext = Factory.CreateContext<IdentityModuleDbContext>();
        var usersBefore = arrangeContext.Users.Count();

        Factory.StartInProduction(AdminSettings);

        using var assertContext = Factory.CreateContext<IdentityModuleDbContext>();
        assertContext.Users.Count().Should().Be(usersBefore);
        var administrator = assertContext.Users.Single(user => user.Id == UserSeed.AdministratorWithChangedPassword.Id);
        administrator.Email.Should().Be(UserSeed.AdministratorWithChangedPassword.Email);
        administrator.PasswordHash.Should().Be(UserSeed.AdministratorWithChangedPassword.PasswordHash);
    }

    [Fact]
    public void Server_starting_with_no_users_writes_no_development_account()
    {
        Factory.Reseed<IdentityModuleDbContext>(IdentitySeed.WithoutUsers);

        Factory.StartInProduction(AdminSettings);

        using var assertContext = Factory.CreateContext<IdentityModuleDbContext>();
        assertContext.Users.Select(user => user.Email).ToList().Should().Equal("server-admin@test.com");
    }

    [Fact]
    public void Server_without_an_administrator_and_without_the_settings_fails_to_start_and_writes_no_user()
    {
        using var arrangeContext = Factory.CreateContext<IdentityModuleDbContext>();
        var usersBefore = arrangeContext.Users.Count();

        var start = () => Factory.StartInProduction(new());

        start.Should().Throw<Exception>();
        using var assertContext = Factory.CreateContext<IdentityModuleDbContext>();
        assertContext.Users.Count().Should().Be(usersBefore);
    }

    [Fact]
    public void Server_with_demo_content_starting_with_no_users_gets_the_demo_explorers_with_the_secret_password_and_no_demo_administrator()
    {
        Factory.Reseed<IdentityModuleDbContext>(IdentitySeed.WithoutUsers);
        var settings = new Dictionary<string, string?>(AdminSettings)
        {
            ["DemoContent:Enabled"] = "true",
            ["DemoContent:Password"] = "DemoSecret1!"
        };

        Factory.StartInProduction(settings);

        using var assertContext = Factory.CreateContext<IdentityModuleDbContext>();
        var users = assertContext.Users.ToList();
        users.Select(user => user.Email).Should().BeEquivalentTo(
            "explorer1@explorer.dev", "explorer2@explorer.dev", "explorer3@explorer.dev", "server-admin@test.com");
        var explorer = users.Single(user => user.Email == "explorer1@explorer.dev");
        new PasswordHasher<ApplicationUser>().VerifyHashedPassword(explorer, explorer.PasswordHash!, "DemoSecret1!")
            .Should().NotBe(PasswordVerificationResult.Failed);
    }

    [Fact]
    public void Server_with_demo_content_but_without_its_password_fails_to_start_and_writes_no_user()
    {
        Factory.Reseed<IdentityModuleDbContext>(IdentitySeed.WithoutUsers);
        var settings = new Dictionary<string, string?>(AdminSettings) { ["DemoContent:Enabled"] = "true" };

        var start = () => Factory.StartInProduction(settings);

        start.Should().Throw<Exception>();
        using var assertContext = Factory.CreateContext<IdentityModuleDbContext>();
        assertContext.Users.Should().BeEmpty();
    }
}
