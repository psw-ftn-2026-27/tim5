using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Domain.Mail;
using Xunit;

namespace Shared.Mail.Tests.Unit.MailTemplates;

public class MailTemplateTests
{
    private static MailTemplate CreateTemplate() =>
        new("Okupljanje ekipe {teamName}", "Ekipa {teamName} se okuplja u {meetingTime}.");

    [Fact]
    public void Rendering_puts_each_value_in_its_place_in_the_subject_and_the_body()
    {
        var template = CreateTemplate();

        var mail = template.Render(new Dictionary<string, string> { ["teamName"] = "Zmajevi", ["meetingTime"] = "18:00" });

        mail.Should().Be(new RenderedMail("Okupljanje ekipe Zmajevi", "Ekipa Zmajevi se okuplja u 18:00."));
    }

    [Fact]
    public void Template_is_not_rendered_without_a_value_for_one_of_its_placeholders()
    {
        var template = CreateTemplate();

        var rendering = () => template.Render(new Dictionary<string, string> { ["teamName"] = "Zmajevi" });

        rendering.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Template_is_not_rendered_with_a_blank_value_for_one_of_its_placeholders(string meetingTime)
    {
        var template = CreateTemplate();

        var rendering = () => template.Render(new Dictionary<string, string> { ["teamName"] = "Zmajevi", ["meetingTime"] = meetingTime });

        rendering.Should().Throw<DomainException>();
    }
}
