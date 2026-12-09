using Payment.Application.Shopping;
using Shared.Domain.Jobs;

namespace Payment.Tests.Integration.Seeds;

internal static class PaymentJobSeed
{
    public static readonly ScheduledJob ScheduledStartOfScheduledDiscountOfExplorer = new(
        DiscountStartJobHandler.JobKind,
        DiscountSeed.ScheduledDiscountOfExplorer.Id,
        DiscountSeed.ScheduledDiscountOfExplorer.Period.StartDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
        "920001");

    public static readonly ScheduledJob ScheduledEndOfScheduledDiscountOfExplorer = new(
        DiscountEndJobHandler.JobKind,
        DiscountSeed.ScheduledDiscountOfExplorer.Id,
        DiscountSeed.ScheduledDiscountOfExplorer.Period.EndDate.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
        "920002");

    public static readonly ScheduledJob ScheduledEndOfActiveDiscountOfExplorer = new(
        DiscountEndJobHandler.JobKind,
        DiscountSeed.ActiveDiscountOfExplorer.Id,
        DiscountSeed.ActiveDiscountOfExplorer.Period.EndDate.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
        "920003");

    public static ScheduledJob[] All =>
        [ScheduledStartOfScheduledDiscountOfExplorer, ScheduledEndOfScheduledDiscountOfExplorer, ScheduledEndOfActiveDiscountOfExplorer];
}
