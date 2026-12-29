using FluentAssertions;
using Payment.Domain.EarningEntries;
using Payment.Domain.PlatformCommissions;
using Xunit;

namespace Payment.Tests.Unit.EarningEntries;

public class EarningEntryTests
{
    [Theory]
    [InlineData(99, 20, 79, 20)]
    [InlineData(150, 20, 120, 30)]
    [InlineData(1, 50, 0, 1)]
    public void The_author_share_is_rounded_down_and_with_the_platform_share_adds_up_to_the_paid_price(
        int paidPrice, int commission, int expectedAuthorShare, int expectedPlatformShare)
    {
        var entry = new EarningEntry(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), paidPrice, paidPrice, paidPrice, null, null, null,
            new CommissionPercentage(commission), new DateTime(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc));

        entry.AuthorShare.Should().Be(expectedAuthorShare);
        entry.PlatformShare.Should().Be(expectedPlatformShare);
    }
}
