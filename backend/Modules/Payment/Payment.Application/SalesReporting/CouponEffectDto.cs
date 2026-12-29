namespace Payment.Application.SalesReporting;

public sealed record CouponEffectDto(Guid CouponId, string Code, int AuthorShareReduction, int SalesCount);
