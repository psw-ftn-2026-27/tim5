using FluentAssertions;
using Identity.Tests.Integration.Seeds;
using Microsoft.Extensions.DependencyInjection;
using Shared.Mail.Core.MailDelivery;
using Xunit;

namespace Shared.Mail.Tests.Integration.MailDelivery;

public class MailDeliveryCommandTests : BaseIntegrationTest
{
    public MailDeliveryCommandTests(MailApiFactory factory) : base(factory) { }

    // DeliverMail has no HTTP entry point; Hangfire calls it, so the test calls the service from the factory.
    [Fact]
    public async Task Delivering_a_mail_sends_it_to_the_address_identity_holds_for_the_user()
    {
        var user = UserSeed.Explorer;
        using var scope = Factory.Services.CreateScope();
        var deliveryService = scope.ServiceProvider.GetRequiredService<MailDeliveryService>();

        await deliveryService.DeliverMailAsync(user.Id, "Okupljanje ekipe Zmajevi", "Ekipa Zmajevi se okuplja u 18:00.");

        Factory.Services.GetRequiredService<RecordedMails>().Sent.Should()
            .Equal(new SentMail(user.Email!, "Okupljanje ekipe Zmajevi", "Ekipa Zmajevi se okuplja u 18:00."));
    }
}
