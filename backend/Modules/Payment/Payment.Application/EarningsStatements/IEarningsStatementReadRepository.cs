using Payment.Application.EarningsTracking;
using Payment.Application.PayoutReviewing;

namespace Payment.Application.EarningsStatements;

public interface IEarningsStatementReadRepository
{
    Task<IReadOnlyList<StatementSummaryDto>> GetByAuthorAsync(Guid authorId);
    Task<StatementDto?> GetByIdForAuthorAsync(Guid id, Guid authorId);
    Task<IReadOnlyList<PendingPayoutReadItemDto>> GetRequestedAsync();
    Task<PayoutStatementDto?> GetByIdAsync(Guid id);
}
