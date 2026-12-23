namespace Identity.Infrastructure;

// Read from the Admin section of the configuration. Only a Production start reads it, and only
// while no administrator exists; the values are secret and blank in appsettings.json.
internal sealed class AdminSettings
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}
