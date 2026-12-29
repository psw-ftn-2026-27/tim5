using Identity.Contracts;
using Payment.Application.EarningsStatements;
using Shared.Domain.Exceptions;

namespace Payment.Application.PayoutReviewing;

public sealed class PayoutReviewingQueries
{
    private readonly IEarningsStatementReadRepository _earningsStatementReadRepository;
    private readonly IIdentityApi _identityApi;

    public PayoutReviewingQueries(IEarningsStatementReadRepository earningsStatementReadRepository, IIdentityApi identityApi)
    {
        _earningsStatementReadRepository = earningsStatementReadRepository;
        _identityApi = identityApi;
    }

    public async Task<IReadOnlyList<PendingPayoutDto>> GetPendingPayoutsAsync()
    {
        var pending = await _earningsStatementReadRepository.GetRequestedAsync();
        var authorIds = pending.Select(item => item.AuthorId).Distinct().ToList();
        var users = await _identityApi.GetByIdsAsync(authorIds);
        var usernamesById = users.ToDictionary(user => user.UserId, user => user.Username);

        return pending
            .Select(item => new PendingPayoutDto(
                item.StatementId,
                item.AuthorId,
                usernamesById.GetValueOrDefault(item.AuthorId),
                item.Year,
                item.Month,
                item.Total))
            .ToList();
    }

    public async Task<PayoutStatementDto> GetPayoutStatementAsync(Guid statementId)
    {
        return await _earningsStatementReadRepository.GetByIdAsync(statementId)
            ?? throw new NotFoundException($"Earnings statement {statementId} does not exist.");
    }
}
