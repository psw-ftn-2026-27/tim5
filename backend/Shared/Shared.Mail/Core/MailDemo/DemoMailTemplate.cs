namespace Shared.Mail.Core.MailDemo;

// The template the demo page sends, written in code the same way a module writes its own.
public static class DemoMailTemplate
{
    public const string Subject = "Okupljanje ekipe {teamName}";

    public const string Body =
        "Zdravo,\n\n" +
        "ekipa {teamName} se okuplja. Vreme okupljanja: {meetingTime}.\n\n" +
        "Vidimo se!\n" +
        "Explorer";
}
