namespace Payment.Application.EarningsStatements;

public sealed record EarningEntryDto(
    Guid Id,
    Guid PurchaseId,
    Guid ProductId,
    string ProductName,
    Guid? BundleId,
    int FullPrice,
    int PaidPrice,
    Guid? DiscountId,
    Guid? CouponId,
    int Commission,
    int AuthorShare,
    int PlatformShare,
    DateTime PurchasedAt);
