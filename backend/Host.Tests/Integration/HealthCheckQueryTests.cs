using System.Net;
using FluentAssertions;
using Xunit;

namespace Host.Tests.Integration;

public class HealthCheckQueryTests : BaseIntegrationTest
{
    public HealthCheckQueryTests(HostApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Anonymous_caller_sees_only_that_the_backend_is_healthy()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync("/api/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync()).Should().Be("Healthy");
    }
}
