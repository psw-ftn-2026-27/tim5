namespace Identity.Tests.Integration.Seeds;

internal static class IdentitySeed
{
    public static object[] All => [.. RoleSeed.All, .. UserSeed.All];

    // The states a Production start is tested from: an administrator already exists, or no user exists yet.
    public static object[] WithAdministrator => [.. All, UserSeed.AdministratorWithChangedPassword, UserSeed.AdministratorWithChangedPasswordRole];

    public static object[] WithoutUsers => RoleSeed.All;
}
