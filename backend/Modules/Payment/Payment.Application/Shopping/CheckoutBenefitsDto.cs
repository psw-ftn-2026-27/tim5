namespace Payment.Application.Shopping;

public sealed record CheckoutBenefitsDto(string? CouponCode, Guid? GiftCardId, int ShownTotal);
