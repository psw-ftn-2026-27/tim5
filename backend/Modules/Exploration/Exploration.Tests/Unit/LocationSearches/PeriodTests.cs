using Exploration.Domain.LocationSearches;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Xunit;

namespace Exploration.Tests.Unit.LocationSearches;

public class PeriodTests
{
    [Fact]
    public void Period_cannot_start_after_it_ends()
    {
        var creation = () => new Period(new DateOnly(2026, 11, 21), new DateOnly(2026, 11, 20));

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Moment_late_on_the_last_day_belongs_to_the_period()
    {
        var period = new Period(new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 20));

        var contains = period.Contains(new DateTime(2026, 11, 20, 23, 59, 59, DateTimeKind.Utc));

        contains.Should().BeTrue();
    }
}
