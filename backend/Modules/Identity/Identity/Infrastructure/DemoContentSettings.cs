namespace Identity.Infrastructure;

// Read from the DemoContent section of the configuration. Only a Production start reads it:
// when Enabled is set and no user exists yet, the demo explorers are created with Password.
// Development always seeds the demo users with the development password and ignores it.
internal sealed class DemoContentSettings
{
    public bool Enabled { get; set; }
    public string Password { get; set; } = "";
}
