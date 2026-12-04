using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Mail.Core.MailDemo;
using Shared.Tests;
using Xunit;

namespace Shared.Mail.Tests.Integration.MailSending;

public class MailSendingCommandTests : BaseIntegrationTest
{
    public MailSendingCommandTests(MailApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Sending_a_mail_to_two_users_hands_over_one_rendered_delivery_for_each_of_them()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var dto = new DemoMailDto(
            [WellKnownUsers.Explorer, WellKnownUsers.SecondExplorer],
            new Dictionary<string, string> { ["teamName"] = "Zmajevi", ["meetingTime"] = "subota u 10h" });
        var deliveryCountBefore = GetEnqueuedDeliveries().Count;

        var response = await client.PostAsJsonAsync("/api/platform/mail-demo", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var deliveries = GetEnqueuedDeliveries();
        deliveries.Count.Should().Be(deliveryCountBefore + 2);
        deliveries.Should().Contain(delivery => delivery.RecipientId == WellKnownUsers.Explorer
            && delivery.Subject.Contains("Zmajevi") && delivery.Body.Contains("subota u 10h"));
        deliveries.Should().Contain(delivery => delivery.RecipientId == WellKnownUsers.SecondExplorer
            && delivery.Subject.Contains("Zmajevi") && delivery.Body.Contains("subota u 10h"));
    }

    [Fact]
    public async Task Sending_a_mail_without_a_value_the_template_requires_is_rejected_and_hands_over_no_delivery()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var dto = new DemoMailDto(
            [WellKnownUsers.Explorer],
            new Dictionary<string, string> { ["teamName"] = "Zmajevi" });
        var deliveryCountBefore = GetEnqueuedDeliveries().Count;

        var response = await client.PostAsJsonAsync("/api/platform/mail-demo", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        GetEnqueuedDeliveries().Count.Should().Be(deliveryCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_send_a_mail()
    {
        var client = Factory.CreateClient();
        var dto = new DemoMailDto(
            [WellKnownUsers.Explorer],
            new Dictionary<string, string> { ["teamName"] = "Zmajevi", ["meetingTime"] = "subota u 10h" });

        var response = await client.PostAsJsonAsync("/api/platform/mail-demo", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_send_a_mail()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var dto = new DemoMailDto(
            [WellKnownUsers.Explorer],
            new Dictionary<string, string> { ["teamName"] = "Zmajevi", ["meetingTime"] = "subota u 10h" });

        var response = await client.PostAsJsonAsync("/api/platform/mail-demo", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
