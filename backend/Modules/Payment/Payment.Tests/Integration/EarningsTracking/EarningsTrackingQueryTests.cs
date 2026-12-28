using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.EarningsTracking;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.EarningsTracking;

public class EarningsTrackingQueryTests : BaseIntegrationTest
{
    public EarningsTrackingQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Author_sees_only_their_own_statements_in_the_list()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var statements = await client.GetFromJsonAsync<List<StatementSummaryDto>>("/api/payment/earnings", JsonOptions);

        statements!.Select(statement => statement.Id).Should().BeEquivalentTo(
            EarningsStatementSeed.All
                .Where(statement => statement.AuthorId == WellKnownUsers.Explorer)
                .Select(statement => statement.Id));
    }

    [Fact]
    public async Task Another_authors_statement_is_not_shown()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync(
            $"/api/payment/earnings/{EarningsStatementSeed.CalculatedNovemberStatementOfSecondExplorer.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
