using Payment.Application.EarningsStatements;
using Payment.Domain.EarningsStatements;

namespace Payment.Application.PayoutReviewing;

public sealed record PayoutStatementDto(
    Guid Id,
    int Year,
    int Month,
    int Total,
    EarningsStatementStatus Status,
    DateTime? PaidAt,
    string? RejectionReason,
    IReadOnlyList<EarningEntryDto> Entries);
