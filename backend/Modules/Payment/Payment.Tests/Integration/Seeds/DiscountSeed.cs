using Payment.Domain.Discounts;
using Shared.Tests;

namespace Payment.Tests.Integration.Seeds;

internal static class DiscountSeed
{
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.UtcNow);

    public static readonly Discount ScheduledDiscountOfExplorer = new(
        WellKnownUsers.Explorer,
        [new DiscountProduct(ProductSeed.PaidTour.EntityId, ProductSeed.PaidTour.OwnerId, ProductSeed.PaidTour.Price)],
        new DiscountPercentage(20),
        new DiscountPeriod(Today.AddDays(10), Today.AddDays(15)),
        Today);

    public static readonly Discount ActiveDiscountOfExplorer = new(
        WellKnownUsers.Explorer,
        [new DiscountProduct(ProductSeed.SecondPaidTour.EntityId, ProductSeed.SecondPaidTour.OwnerId, ProductSeed.SecondPaidTour.Price)],
        new DiscountPercentage(30),
        new DiscountPeriod(Today.AddDays(-2), Today.AddDays(5)),
        Today.AddDays(-3));

    public static readonly Discount EndedDiscountOfExplorer = new(
        WellKnownUsers.Explorer,
        [new DiscountProduct(ProductSeed.ArchivedPaidTour.EntityId, ProductSeed.ArchivedPaidTour.OwnerId, ProductSeed.ArchivedPaidTour.Price)],
        new DiscountPercentage(40),
        new DiscountPeriod(Today.AddDays(-19), Today.AddDays(-10)),
        Today.AddDays(-20));

    public static readonly Discount ScheduledDiscountOfSecondExplorer = new(
        WellKnownUsers.SecondExplorer,
        [new DiscountProduct(ProductSeed.OtherOwnersTour.EntityId, ProductSeed.OtherOwnersTour.OwnerId, ProductSeed.OtherOwnersTour.Price)],
        new DiscountPercentage(25),
        new DiscountPeriod(Today.AddDays(10), Today.AddDays(15)),
        Today);

    public static readonly Discount ActiveDiscountOfSecondExplorer = new(
        WellKnownUsers.SecondExplorer,
        [new DiscountProduct(ProductSeed.OtherOwnersTour.EntityId, ProductSeed.OtherOwnersTour.OwnerId, ProductSeed.OtherOwnersTour.Price)],
        new DiscountPercentage(15),
        new DiscountPeriod(Today.AddDays(-2), Today.AddDays(5)),
        Today.AddDays(-3));

    public static readonly Discount EndedDiscountWithSalesOfExplorer = new(
        WellKnownUsers.Explorer,
        [
            new DiscountProduct(
                ProductSeed.TourListedLongBeforeEndedDiscountWithSales.EntityId,
                ProductSeed.TourListedLongBeforeEndedDiscountWithSales.OwnerId,
                ProductSeed.TourListedLongBeforeEndedDiscountWithSales.Price),
            new DiscountProduct(
                ProductSeed.TourListedShortlyBeforeEndedDiscountWithSales.EntityId,
                ProductSeed.TourListedShortlyBeforeEndedDiscountWithSales.OwnerId,
                ProductSeed.TourListedShortlyBeforeEndedDiscountWithSales.Price)
        ],
        new DiscountPercentage(35),
        new DiscountPeriod(Today.AddDays(-30), Today.AddDays(-21)),
        Today.AddDays(-34));

    public static readonly Discount DiscountEndedEarlyBeforeItsEndDateOfExplorer = new(
        WellKnownUsers.Explorer,
        [new DiscountProduct(ProductSeed.TourWithDiscountEndedEarly.EntityId, ProductSeed.TourWithDiscountEndedEarly.OwnerId, ProductSeed.TourWithDiscountEndedEarly.Price)],
        new DiscountPercentage(45),
        new DiscountPeriod(Today.AddDays(-2), Today.AddDays(5)),
        Today.AddDays(-3));

    static DiscountSeed()
    {
        DiscountEndedEarlyBeforeItsEndDateOfExplorer.EndEarly(DateTime.UtcNow);
    }

    public static Discount[] All =>
        [ScheduledDiscountOfExplorer, ActiveDiscountOfExplorer, EndedDiscountOfExplorer, ScheduledDiscountOfSecondExplorer, ActiveDiscountOfSecondExplorer,
            EndedDiscountWithSalesOfExplorer, DiscountEndedEarlyBeforeItsEndDateOfExplorer];
}
