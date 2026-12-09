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

    public static readonly ShoppingCart BuyersCartWithProductUnknownToExploration = new(WalletSeed.BuyersWalletWithProductUnknownToExplorationInCart.TouristId);

    public static readonly ShoppingCart CartWithBundleOfBuyerOwningOneBundleProduct = new(WalletSeed.WalletOfBundleBuyerOwningOneBundleProduct.TouristId);

    public static readonly ShoppingCart CartWithBundleNoLongerBelowSum = new(WalletSeed.WalletOfBundleBuyerWithBundleNoLongerBelowSumInCart.TouristId);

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
        BuyersCartWithProductUnknownToExploration.AddItem(
            ProductSeed.PaidProductUnknownToExploration.EntityId, ProductSeed.PaidProductUnknownToExploration.Name, ProductSeed.PaidProductUnknownToExploration.Price, ProductSeed.PaidProductUnknownToExploration.OwnerId, false, false, []);
        CartWithBundleOfBuyerOwningOneBundleProduct.AddItem(
            ProductSeed.PublishedBundleOfExplorer.EntityId, ProductSeed.PublishedBundleOfExplorer.Name, ProductSeed.PublishedBundleOfExplorer.Price, ProductSeed.PublishedBundleOfExplorer.OwnerId, false, false, BundleSeed.PublishedBundleOfExplorer.ProductIds);
        CartWithBundleNoLongerBelowSum.AddItem(
            ProductSeed.PublishedBundleNoLongerBelowCurrentSum.EntityId, ProductSeed.PublishedBundleNoLongerBelowCurrentSum.Name, ProductSeed.PublishedBundleNoLongerBelowCurrentSum.Price, ProductSeed.PublishedBundleNoLongerBelowCurrentSum.OwnerId, false, false, BundleSeed.PublishedBundleNoLongerBelowCurrentSum.ProductIds);
    }

    public static ShoppingCart[] All => [SecondExplorersCartWithPaidTour, CartWithTwoTours, BuyersCartWithEnoughEC, BuyersCartShortOfEC, BuyersCartWithArchivedTour, CartWithOnlyFreeTourOfTouristWithoutWallet, BuyersCartWithProductUnknownToExploration, CartWithBundleOfBuyerOwningOneBundleProduct, CartWithBundleNoLongerBelowSum];
}
