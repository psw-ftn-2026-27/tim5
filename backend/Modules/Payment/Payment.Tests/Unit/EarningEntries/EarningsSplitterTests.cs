using FluentAssertions;
using Payment.Domain.Bundles;
using Payment.Domain.Coupons;
using Payment.Domain.EarningEntries;
using Payment.Domain.GiftCards;
using Payment.Domain.PlatformCommissions;
using Payment.Domain.Products;
using Payment.Domain.ShoppingCarts;
using Payment.Domain.Wallets;
using Xunit;

namespace Payment.Tests.Unit.EarningEntries;

public class EarningsSplitterTests
{
    private static readonly Guid AuthorId = Guid.Parse("00000000-0000-0000-0000-000000000001");
    private static readonly Guid BuyerId = Guid.Parse("00000000-0000-0000-0000-000000000002");
    private static readonly Guid PurchaseId = Guid.Parse("00000000-0000-0000-0000-000000000003");
    private static readonly DateTime Now = new(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void A_gift_card_lowers_neither_the_paid_price_nor_the_author_share()
    {
        var tourId = Guid.NewGuid();
        var giftCard = new GiftCard(Guid.NewGuid(), BuyerId, new Amount(100), "Gift", Now);
        var calculation = new BenefitCalculator().Calculate(
            [new CheckoutItem(tourId, "Tour", 150, AuthorId)], null, null, giftCard, BuyerId, Now);
        var soldItems = new List<SoldItem> { new(tourId, AuthorId, 150, 150, null) };

        var entries = Split(soldItems, calculation, new Dictionary<Guid, IReadOnlyList<BundleProduct>>());

        var entry = entries.Should().ContainSingle().Subject;
        entry.PaidPrice.Should().Be(150);
        entry.AuthorShare.Should().Be(120);
    }

    [Fact]
    public void A_bundle_is_split_in_proportion_to_individual_prices_over_only_the_products_it_unlocks_for_the_buyer()
    {
        var ownedId = Guid.NewGuid();
        var cheaperId = Guid.NewGuid();
        var dearerId = Guid.NewGuid();
        var bundleProducts = new List<BundleProduct>
        {
            new(ownedId, "Owned", AuthorId, new Price(100), false, false),
            new(cheaperId, "Cheaper", AuthorId, new Price(200), false, false),
            new(dearerId, "Dearer", AuthorId, new Price(300), false, false)
        };
        var bundle = new Bundle(AuthorId, "Bundle", new Price(500), bundleProducts);
        var productsToUnlock = bundle.ProductsToUnlock([ownedId]);
        var unlockedProducts = bundleProducts.Where(product => productsToUnlock.Contains(product.ProductId)).ToList();
        var bundlePrice = bundle.PriceFor(bundleProducts, [ownedId]).FinalPrice;
        var calculation = new BenefitCalculator().Calculate(
            [new CheckoutItem(bundle.Id, "Bundle", bundlePrice, AuthorId)], null, null, null, BuyerId, Now);
        var soldItems = new List<SoldItem> { new(bundle.Id, AuthorId, 500, bundlePrice, null) };

        var entries = Split(soldItems, calculation, new Dictionary<Guid, IReadOnlyList<BundleProduct>> { [bundle.Id] = unlockedProducts });

        entries.Select(entry => (entry.ProductId, entry.PaidPrice, entry.BundleId))
            .Should().BeEquivalentTo([(cheaperId, 160, (Guid?)bundle.Id), (dearerId, 240, (Guid?)bundle.Id)]);
    }

    [Fact]
    public void A_bundles_price_before_the_coupon_is_split_over_its_products_in_the_same_proportion_as_its_paid_price()
    {
        var cheaperId = Guid.NewGuid();
        var dearerId = Guid.NewGuid();
        var bundleProducts = new List<BundleProduct>
        {
            new(cheaperId, "Cheaper", AuthorId, new Price(200), false, false),
            new(dearerId, "Dearer", AuthorId, new Price(300), false, false)
        };
        var bundle = new Bundle(AuthorId, "Bundle", new Price(400), bundleProducts);
        var coupon = new Coupon("QUART001", AuthorId, null, 25, new DateOnly(2026, 12, 31), Now);
        var calculation = new BenefitCalculator().Calculate(
            [new CheckoutItem(bundle.Id, "Bundle", 400, AuthorId)], coupon, coupon.Code, null, BuyerId, Now);
        var soldItems = new List<SoldItem> { new(bundle.Id, AuthorId, 400, 400, null) };

        var entries = Split(soldItems, calculation, new Dictionary<Guid, IReadOnlyList<BundleProduct>> { [bundle.Id] = bundleProducts });

        entries.Select(entry => (entry.ProductId, entry.PriceBeforeCoupon, entry.PaidPrice))
            .Should().BeEquivalentTo([(cheaperId, (int?)160, 120), (dearerId, (int?)240, 180)]);
    }

    [Fact]
    public void A_discount_and_a_coupon_lower_only_the_item_they_apply_to()
    {
        var discountedId = Guid.NewGuid();
        var couponedId = Guid.NewGuid();
        var discountId = Guid.NewGuid();
        var coupon = new Coupon("HALF0001", AuthorId, couponedId, 50, new DateOnly(2026, 12, 31), Now);
        var calculation = new BenefitCalculator().Calculate(
            [new CheckoutItem(discountedId, "Discounted", 140, AuthorId), new CheckoutItem(couponedId, "Couponed", 100, AuthorId)],
            coupon, coupon.Code, null, BuyerId, Now);
        var soldItems = new List<SoldItem>
        {
            new(discountedId, AuthorId, 200, 140, discountId),
            new(couponedId, AuthorId, 100, 100, null)
        };

        var entries = Split(soldItems, calculation, new Dictionary<Guid, IReadOnlyList<BundleProduct>>());

        entries.Select(entry => (entry.ProductId, entry.PaidPrice, entry.DiscountId, entry.CouponId))
            .Should().BeEquivalentTo([
                (discountedId, 140, (Guid?)discountId, (Guid?)null),
                (couponedId, 50, (Guid?)null, (Guid?)coupon.Id)]);
    }

    private static IReadOnlyList<EarningEntry> Split(
        IReadOnlyList<SoldItem> soldItems,
        CheckoutCalculation calculation,
        IReadOnlyDictionary<Guid, IReadOnlyList<BundleProduct>> unlockedBundleProducts)
    {
        return new EarningsSplitter().Split(
            PurchaseId, soldItems, calculation, unlockedBundleProducts, PlatformCommission.CreateDefault(), Now);
    }
}
