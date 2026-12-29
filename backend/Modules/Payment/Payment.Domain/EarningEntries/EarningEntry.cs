using Payment.Domain.PlatformCommissions;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Payment.Domain.EarningEntries;

// What one sold product earned in one purchase. Written once at checkout and never changed.
public sealed class EarningEntry : AggregateRoot
{
    public Guid PurchaseId { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid AuthorId { get; private set; }
    public int FullPrice { get; private set; }
    public int PaidPrice { get; private set; }
    // The price after the product discount and before the coupon; empty for entries written before it was recorded.
    public int? PriceBeforeCoupon { get; private set; }
    public Guid? DiscountId { get; private set; }
    public Guid? CouponId { get; private set; }
    public Guid? BundleId { get; private set; }
    public CommissionPercentage Commission { get; private set; } = null!;
    public int AuthorShare { get; private set; }
    public int PlatformShare { get; private set; }
    public DateTime PurchasedAt { get; private set; }

    private EarningEntry() { }

    public EarningEntry(
        Guid purchaseId,
        Guid productId,
        Guid authorId,
        int fullPrice,
        int paidPrice,
        int? priceBeforeCoupon,
        Guid? discountId,
        Guid? couponId,
        Guid? bundleId,
        CommissionPercentage commission,
        DateTime purchasedAt) : base(Guid.NewGuid())
    {
        if (fullPrice < 0 || paidPrice < 0 || priceBeforeCoupon < 0)
        {
            throw new DomainException("An earning cannot have a negative price.");
        }

        PurchaseId = purchaseId;
        ProductId = productId;
        AuthorId = authorId;
        FullPrice = fullPrice;
        PaidPrice = paidPrice;
        PriceBeforeCoupon = priceBeforeCoupon;
        DiscountId = discountId;
        CouponId = couponId;
        BundleId = bundleId;
        Commission = commission;
        // The author's share is rounded down to a whole EC; the platform keeps the rest.
        AuthorShare = paidPrice * (100 - commission.Value) / 100;
        PlatformShare = paidPrice - AuthorShare;
        PurchasedAt = purchasedAt;
    }
}
