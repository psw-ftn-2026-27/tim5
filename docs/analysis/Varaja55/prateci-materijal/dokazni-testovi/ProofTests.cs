using FluentAssertions;
using Payment.Domain.Bundles;
using Payment.Domain.Coupons;
using Payment.Domain.EarningEntries;
using Payment.Domain.PlatformCommissions;
using Payment.Domain.Products;
using Payment.Domain.ShoppingCarts;
using Shared.Domain.Exceptions;
using Xunit;
namespace Payment.Tests.Unit;
public class ProofTests
{
    private static readonly Guid Author = Guid.NewGuid();
    private static readonly Guid Buyer = Guid.NewGuid();
    private static readonly DateTime Now = new(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);
    private static IReadOnlyList<EarningEntry> Split(SoldItem sold, CheckoutCalculation c, Dictionary<Guid, IReadOnlyList<BundleProduct>> b) =>
        new EarningsSplitter().Split(Guid.NewGuid(), [sold], c, b, PlatformCommission.CreateDefault(), Now);
    [Fact] public void P1()
    {
        var id = Guid.NewGuid(); var cart = new ShoppingCart(Buyer);
        cart.AddItem(id, "T", new Price(150), Author, false, false, []);
        var pay = () => cart.Checkout([], new Dictionary<Guid, Price> { [id] = new Price(200) }, 150);
        pay.Should().Throw<DomainException>();
    }
    [Fact] public void P3()
    {
        var b = Guid.NewGuid();
        var products = Enumerable.Range(0, 3).Select(i => new BundleProduct(Guid.NewGuid(), "P" + i, Author, new Price(100), false, false)).ToList();
        var c = new BenefitCalculator().Calculate([new CheckoutItem(b, "B", 200, Author)], null, null, null, Buyer, Now);
        Split(new SoldItem(b, Author, 200, 200, null), c, new() { [b] = products }).Sum(e => e.PaidPrice).Should().Be(200);
    }
    [Fact] public void P4()
    {
        var t = Guid.NewGuid();
        var c = new BenefitCalculator().Calculate([new CheckoutItem(t, "T", 140, Author)], null, null, null, Buyer, Now);
        Split(new SoldItem(t, Author, 200, 140, Guid.NewGuid()), c, []).Single().FullPrice.Should().Be(200);
    }
    [Fact] public void P5()
    {
        var t = Guid.NewGuid(); var k = new Coupon("HALF0001", Author, null, 50, new DateOnly(2026, 12, 31), Now);
        var c = new BenefitCalculator().Calculate([new CheckoutItem(t, "T", 100, Author)], k, k.Code, null, Buyer, Now);
        Split(new SoldItem(t, Author, 100, 100, null), c, []).Single().PriceBeforeCoupon.Should().Be(100);
    }
    [Fact] public void P7()
    {
        var k = new Coupon("OTHER001", Guid.NewGuid(), null, 50, new DateOnly(2026, 12, 31), Now);
        new BenefitCalculator().Calculate([new CheckoutItem(Guid.NewGuid(), "T", 100, Author)], k, k.Code, null, Buyer, Now).CouponMessage.Should().NotBeNull();
    }
    [Fact] public void P8()
    {
        var k = new Coupon("OTHER001", Author, Guid.NewGuid(), 50, new DateOnly(2026, 12, 31), Now);
        new BenefitCalculator().Calculate([new CheckoutItem(Guid.NewGuid(), "T", 100, Author)], k, k.Code, null, Buyer, Now).Total.Should().Be(100);
    }
}
