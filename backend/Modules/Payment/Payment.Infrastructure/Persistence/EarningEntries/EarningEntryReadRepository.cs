using Microsoft.EntityFrameworkCore;
using Payment.Application.EarningEntries;
using Payment.Application.SalesReporting;
using Payment.Domain.EarningEntries;

namespace Payment.Infrastructure.Persistence.EarningEntries;

internal sealed class EarningEntryReadRepository : IEarningEntryReadRepository
{
    private readonly PaymentDbContext _dbContext;

    public EarningEntryReadRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<SalesOverviewDto> GetSalesOverviewAsync(Guid authorId, SalesPeriod period, Guid? productId)
    {
        var start = period.From.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = period.To.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var entries = await _dbContext.EarningEntries
            .Where(entry => entry.AuthorId == authorId && entry.PurchasedAt >= start && entry.PurchasedAt < end)
            .Where(entry => productId == null || entry.ProductId == productId)
            .Select(entry => new SoldEntry(
                entry.PurchaseId,
                entry.BundleId,
                entry.FullPrice,
                entry.PriceBeforeCoupon,
                entry.DiscountId,
                entry.CouponId,
                entry.Commission.Value,
                entry.AuthorShare,
                entry.PurchasedAt))
            .ToListAsync();

        var singleEntries = entries.Where(entry => entry.BundleId is null).ToList();
        var bundleEntries = entries.Where(entry => entry.BundleId is not null).ToList();

        return new SalesOverviewDto(
            period.From,
            period.To,
            entries.Sum(entry => Share(entry.FullPrice, entry.Commission)),
            entries.Sum(entry => entry.AuthorShare),
            await GetDiscountEffectsAsync(entries),
            await GetCouponEffectsAsync(entries),
            new SalesChannelDto(singleEntries.Count, singleEntries.Sum(entry => entry.AuthorShare)),
            new SalesChannelDto(
                bundleEntries.Select(entry => (entry.PurchaseId, entry.BundleId)).Distinct().Count(),
                bundleEntries.Sum(entry => entry.AuthorShare)),
            await GetAveragePurchaseAmountAsync(entries),
            GetDailyEarnings(entries, period));
    }

    private async Task<IReadOnlyList<DiscountEffectDto>> GetDiscountEffectsAsync(List<SoldEntry> entries)
    {
        var discountIds = entries.Where(entry => entry.DiscountId is not null).Select(entry => entry.DiscountId!.Value).Distinct().ToList();
        var discounts = await _dbContext.Discounts
            .Where(discount => discountIds.Contains(discount.Id))
            .Select(discount => new { discount.Id, Percentage = discount.Percentage.Value, discount.Period.StartDate, discount.Period.EndDate })
            .ToListAsync();

        return discounts
            .Select(discount =>
            {
                var discounted = entries.Where(entry => entry.DiscountId == discount.Id).ToList();
                return new DiscountEffectDto(
                    discount.Id,
                    discount.Percentage,
                    discount.StartDate,
                    discount.EndDate,
                    discounted.Sum(DiscountReduction),
                    discounted.Select(entry => entry.PurchaseId).Distinct().Count());
            })
            .OrderBy(effect => effect.StartDate)
            .ToList();
    }

    private async Task<IReadOnlyList<CouponEffectDto>> GetCouponEffectsAsync(List<SoldEntry> entries)
    {
        var couponIds = entries.Where(entry => entry.CouponId is not null).Select(entry => entry.CouponId!.Value).Distinct().ToList();
        var coupons = await _dbContext.Coupons
            .Where(coupon => couponIds.Contains(coupon.Id))
            .Select(coupon => new { coupon.Id, coupon.Code })
            .ToListAsync();

        return coupons
            .Select(coupon =>
            {
                var couponed = entries.Where(entry => entry.CouponId == coupon.Id).ToList();
                return new CouponEffectDto(
                    coupon.Id,
                    coupon.Code,
                    couponed.Sum(CouponReduction),
                    couponed.Select(entry => entry.PurchaseId).Distinct().Count());
            })
            .OrderBy(effect => effect.Code)
            .ToList();
    }

    // A purchase's amount is what was paid for all of its items, other authors' included, before the gift card.
    private async Task<decimal> GetAveragePurchaseAmountAsync(List<SoldEntry> entries)
    {
        var purchaseIds = entries.Select(entry => entry.PurchaseId).Distinct().ToList();
        var purchaseAmounts = await _dbContext.EarningEntries
            .Where(entry => purchaseIds.Contains(entry.PurchaseId))
            .GroupBy(entry => entry.PurchaseId)
            .Select(purchase => purchase.Sum(entry => entry.PaidPrice))
            .ToListAsync();

        return purchaseAmounts.Count == 0 ? 0 : Math.Round((decimal)purchaseAmounts.Sum() / purchaseAmounts.Count, 2);
    }

    private static IReadOnlyList<DailyEarningsDto> GetDailyEarnings(List<SoldEntry> entries, SalesPeriod period)
    {
        var earningsByDay = entries
            .GroupBy(entry => DateOnly.FromDateTime(entry.PurchasedAt))
            .ToDictionary(day => day.Key, day => day.Sum(entry => entry.AuthorShare));

        var days = new List<DailyEarningsDto>();
        for (var day = period.From; day <= period.To; day = day.AddDays(1))
        {
            days.Add(new DailyEarningsDto(day, earningsByDay.GetValueOrDefault(day, 0)));
        }

        return days;
    }

    // The author's share of a price, rounded down to a whole EC the same way as in EarningEntry.
    private static int Share(int price, int commission) => price * (100 - commission) / 100;

    // An entry written before the price before the coupon was recorded gives its whole reduction to the coupon, if it has one.
    private static int DiscountReduction(SoldEntry entry)
    {
        if (entry.PriceBeforeCoupon is int priceBeforeCoupon)
        {
            return Share(entry.FullPrice, entry.Commission) - Share(priceBeforeCoupon, entry.Commission);
        }

        return entry.CouponId is null ? Share(entry.FullPrice, entry.Commission) - entry.AuthorShare : 0;
    }

    private static int CouponReduction(SoldEntry entry)
    {
        var priceBeforeCoupon = entry.PriceBeforeCoupon ?? entry.FullPrice;
        return Share(priceBeforeCoupon, entry.Commission) - entry.AuthorShare;
    }

    private sealed record SoldEntry(
        Guid PurchaseId,
        Guid? BundleId,
        int FullPrice,
        int? PriceBeforeCoupon,
        Guid? DiscountId,
        Guid? CouponId,
        int Commission,
        int AuthorShare,
        DateTime PurchasedAt);
}
