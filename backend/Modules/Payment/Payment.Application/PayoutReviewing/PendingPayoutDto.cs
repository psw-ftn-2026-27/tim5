namespace Payment.Application.PayoutReviewing;

public sealed record PendingPayoutDto(Guid StatementId, Guid AuthorId, string? AuthorUsername, int Year, int Month, int Total);
