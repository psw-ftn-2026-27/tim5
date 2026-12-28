using Payment.Application.EarningsStatements;
using Shared.Domain.Exceptions;

namespace Payment.Application.EarningsTracking;

public sealed class EarningsTrackingQueries
{
    private readonly IEarningsStatementReadRepository _earningsStatementReadRepository;

    public EarningsTrackingQueries(IEarningsStatementReadRepository earningsStatementReadRepository)
    {
        _earningsStatementReadRepository = earningsStatementReadRepository;
    }

    public async Task<IReadOnlyList<StatementSummaryDto>> GetMyStatementsAsync(Guid authorId)
    {
        return await _earningsStatementReadRepository.GetByAuthorAsync(authorId);
    }

    public async Task<StatementDto> GetMyStatementAsync(Guid authorId, Guid statementId)
    {
        return await _earningsStatementReadRepository.GetByIdForAuthorAsync(statementId, authorId)
            ?? throw new NotFoundException($"Earnings statement {statementId} does not exist.");
    }
}
