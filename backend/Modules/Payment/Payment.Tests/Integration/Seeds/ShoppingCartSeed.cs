using Payment.Domain.ShoppingCarts;
using Shared.Tests;

namespace Payment.Tests.Integration.Seeds;

internal static class ShoppingCartSeed
{
    public static readonly ShoppingCart SecondExplorersCartWithPaidTour = new(WellKnownUsers.SecondExplorer);

    public static readonly ShoppingCart CartWithTwoTours = new(Guid.Parse("00000000-0000-0000-0005-000000000001"));

    public static readonly ShoppingCart BuyersCartWithEnoughEC = new(WalletSeed.BuyersWalletWithEnoughEC.TouristId);

    public static readonly ShoppingCart BuyersCartShortOfEC = new(WalletSeed.BuyersWalletShortOfEC.TouristId);

    public static readonly ShoppingCart BuyersCartWithArchivedTour = new(WalletSeed.BuyersWalletWithArchivedTourInCart.TouristId);

    public static readonly ShoppingCart CartWithOnlyFreeTourOfTouristWithoutWallet = new(Guid.Parse("00000000-0000-0000-0005-000000000002"));

    public static readonly ShoppingCart BuyersCartWithPublishedHunt = new(WalletSeed.BuyersWalletWithPublishedHuntInCart.TouristId);

    public static readonly ShoppingCart BuyersCartWithDraftHunt = new(WalletSeed.BuyersWalletWithDraftHuntInCart.TouristId);

    public static readonly ShoppingCart CartWithBundleOfBuyerOwningOneBundleProduct = new(WalletSeed.WalletOfBundleBuyerOwningOneBundleProduct.TouristId);

    public static readonly ShoppingCart CartWithBundleNoLongerBelowSum = new(WalletSeed.WalletOfBundleBuyerWithBundleNoLongerBelowSumInCart.TouristId);

    public static readonly ShoppingCart CartWithBundleWithArchivedTour = new(WalletSeed.WalletOfBundleBuyerWithBundleWithArchivedTourInCart.TouristId);

    public static readonly ShoppingCart BuyersCartWithDiscountedTour = new(WalletSeed.BuyersWalletWithDiscountedTourInCart.TouristId);

    public static readonly ShoppingCart CartWithTourOfDiscountEndedEarlyAtDiscountedPrice = new(Guid.Parse("00000000-0000-0000-0005-000000000003"));

    public static readonly ShoppingCart SecondCartWithTourOfDiscountEndedEarlyAtDiscountedPrice = new(Guid.Parse("00000000-0000-0000-0005-000000000004"));

    static ShoppingCartSeed()
    {
        SecondExplorersCartWithPaidTour.AddItem(
            ProductSeed.PaidTour.EntityId, ProductSeed.PaidTour.Name, ProductSeed.PaidTour.Price, ProductSeed.PaidTour.OwnerId, false, false, []);
        CartWithTwoTours.AddItem(
            ProductSeed.PaidTour.EntityId, ProductSeed.PaidTour.Name, ProductSeed.PaidTour.Price, ProductSeed.PaidTour.OwnerId, false, false, []);
        CartWithTwoTours.AddItem(
            ProductSeed.SecondPaidTour.EntityId, ProductSeed.SecondPaidTour.Name, ProductSeed.SecondPaidTour.Price, ProductSeed.SecondPaidTour.OwnerId, false, false, []);
        BuyersCartWithEnoughEC.AddItem(
            ProductSeed.PaidTour.EntityId, ProductSeed.PaidTour.Name, ProductSeed.PaidTour.Price, ProductSeed.PaidTour.OwnerId, false, false, []);
        BuyersCartWithEnoughEC.AddItem(
            ProductSeed.SecondPaidTour.EntityId, ProductSeed.SecondPaidTour.Name, ProductSeed.SecondPaidTour.Price, ProductSeed.SecondPaidTour.OwnerId, false, false, []);
        BuyersCartShortOfEC.AddItem(
            ProductSeed.PaidTour.EntityId, ProductSeed.PaidTour.Name, ProductSeed.PaidTour.Price, ProductSeed.PaidTour.OwnerId, false, false, []);
        BuyersCartShortOfEC.AddItem(
            ProductSeed.SecondPaidTour.EntityId, ProductSeed.SecondPaidTour.Name, ProductSeed.SecondPaidTour.Price, ProductSeed.SecondPaidTour.OwnerId, false, false, []);
        BuyersCartWithArchivedTour.AddItem(
            ProductSeed.ArchivedPaidTour.EntityId, ProductSeed.ArchivedPaidTour.Name, ProductSeed.ArchivedPaidTour.Price, ProductSeed.ArchivedPaidTour.OwnerId, false, false, []);
        CartWithOnlyFreeTourOfTouristWithoutWallet.AddItem(
            ProductSeed.PublishedFreeTour.EntityId, ProductSeed.PublishedFreeTour.Name, ProductSeed.PublishedFreeTour.Price, ProductSeed.PublishedFreeTour.OwnerId, false, false, []);
        BuyersCartWithPublishedHunt.AddItem(
            ProductSeed.PaidPublishedHunt.EntityId, ProductSeed.PaidPublishedHunt.Name, ProductSeed.PaidPublishedHunt.Price, ProductSeed.PaidPublishedHunt.OwnerId, false, false, []);
        BuyersCartWithDraftHunt.AddItem(
            ProductSeed.PaidDraftHunt.EntityId, ProductSeed.PaidDraftHunt.Name, ProductSeed.PaidDraftHunt.Price, ProductSeed.PaidDraftHunt.OwnerId, false, false, []);
        BuyersCartWithDiscountedTour.AddItem(
            ProductSeed.SecondPaidTour.EntityId,
            ProductSeed.SecondPaidTour.Name,
            DiscountSeed.ActiveDiscountOfExplorer.Percentage.ApplyTo(ProductSeed.SecondPaidTour.Price),
            ProductSeed.SecondPaidTour.OwnerId,
            false, false, []);
        CartWithTourOfDiscountEndedEarlyAtDiscountedPrice.AddItem(
            ProductSeed.TourWithDiscountEndedEarly.EntityId,
            ProductSeed.TourWithDiscountEndedEarly.Name,
            DiscountSeed.DiscountEndedEarlyBeforeItsEndDateOfExplorer.Percentage.ApplyTo(ProductSeed.TourWithDiscountEndedEarly.Price),
            ProductSeed.TourWithDiscountEndedEarly.OwnerId,
            false, false, []);
        SecondCartWithTourOfDiscountEndedEarlyAtDiscountedPrice.AddItem(
            ProductSeed.PaidTour.EntityId, ProductSeed.PaidTour.Name, ProductSeed.PaidTour.Price, ProductSeed.PaidTour.OwnerId, false, false, []);
        SecondCartWithTourOfDiscountEndedEarlyAtDiscountedPrice.AddItem(
            ProductSeed.TourWithDiscountEndedEarly.EntityId,
            ProductSeed.TourWithDiscountEndedEarly.Name,
            DiscountSeed.DiscountEndedEarlyBeforeItsEndDateOfExplorer.Percentage.ApplyTo(ProductSeed.TourWithDiscountEndedEarly.Price),
            ProductSeed.TourWithDiscountEndedEarly.OwnerId,
            false, false, []);
        CartWithBundleOfBuyerOwningOneBundleProduct.AddItem(
            ProductSeed.PublishedBundleOfExplorer.EntityId, ProductSeed.PublishedBundleOfExplorer.Name, ProductSeed.PublishedBundleOfExplorer.Price, ProductSeed.PublishedBundleOfExplorer.OwnerId, false, false, BundleSeed.PublishedBundleOfExplorer.ProductIds);
        CartWithBundleNoLongerBelowSum.AddItem(
            ProductSeed.PublishedBundleNoLongerBelowCurrentSum.EntityId, ProductSeed.PublishedBundleNoLongerBelowCurrentSum.Name, ProductSeed.PublishedBundleNoLongerBelowCurrentSum.Price, ProductSeed.PublishedBundleNoLongerBelowCurrentSum.OwnerId, false, false, BundleSeed.PublishedBundleNoLongerBelowCurrentSum.ProductIds);
        CartWithBundleWithArchivedTour.AddItem(
            ProductSeed.PublishedBundleWithArchivedTour.EntityId, ProductSeed.PublishedBundleWithArchivedTour.Name, ProductSeed.PublishedBundleWithArchivedTour.Price, ProductSeed.PublishedBundleWithArchivedTour.OwnerId, false, false, BundleSeed.PublishedBundleWithArchivedTour.ProductIds);
    }

    public static ShoppingCart[] All => [SecondExplorersCartWithPaidTour, CartWithTwoTours, BuyersCartWithEnoughEC, BuyersCartShortOfEC, BuyersCartWithArchivedTour, CartWithOnlyFreeTourOfTouristWithoutWallet,
            BuyersCartWithPublishedHunt, BuyersCartWithDraftHunt, BuyersCartWithDiscountedTour, CartWithTourOfDiscountEndedEarlyAtDiscountedPrice, SecondCartWithTourOfDiscountEndedEarlyAtDiscountedPrice,
            CartWithBundleOfBuyerOwningOneBundleProduct, CartWithBundleNoLongerBelowSum, CartWithBundleWithArchivedTour];
}
