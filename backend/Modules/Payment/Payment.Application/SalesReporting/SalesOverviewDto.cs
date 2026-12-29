namespace Payment.Application.SalesReporting;

public sealed record SalesOverviewDto(
    DateOnly From,
    DateOnly To,
    int EarningsBeforeReductions,
    int EarningsAfterReductions,
    IReadOnlyList<DiscountEffectDto> Discounts,
    IReadOnlyList<CouponEffectDto> Coupons,
    SalesChannelDto SingleSales,
    SalesChannelDto BundleSales,
    decimal AveragePurchaseAmount,
    IReadOnlyList<DailyEarningsDto> DailyEarnings);
