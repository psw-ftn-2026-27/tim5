using Payment.Application.EarningsStatements;
using Payment.Domain.EarningsStatements;

namespace Payment.Application.EarningsTracking;

public sealed record StatementDto(
    Guid Id,
    int Year,
    int Month,
    int Total,
    EarningsStatementStatus Status,
    string? RejectionReason,
    IReadOnlyList<EarningEntryDto> Entries);
