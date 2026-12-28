using Payment.Domain.EarningsStatements;

namespace Payment.Application.EarningsTracking;

public sealed record StatementSummaryDto(Guid Id, int Year, int Month, int Total, EarningsStatementStatus Status);
