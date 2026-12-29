namespace Payment.Application.PayoutReviewing;

public sealed record PendingPayoutReadItemDto(Guid StatementId, Guid AuthorId, int Year, int Month, int Total);
