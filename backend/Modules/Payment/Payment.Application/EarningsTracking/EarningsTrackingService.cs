using Payment.Application.EarningsStatements;
using Shared.Domain.Exceptions;

namespace Payment.Application.EarningsTracking;

public sealed class EarningsTrackingService
{
    private readonly IEarningsStatementRepository _earningsStatementRepository;
    private readonly IUnitOfWork _unitOfWork;

    public EarningsTrackingService(IEarningsStatementRepository earningsStatementRepository, IUnitOfWork unitOfWork)
    {
        _earningsStatementRepository = earningsStatementRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task RequestPayoutAsync(Guid authorId, Guid statementId)
    {
        var statement = await _earningsStatementRepository.GetByIdAsync(statementId)
            ?? throw new NotFoundException($"Earnings statement {statementId} does not exist.");

        statement.RequestPayout(authorId);
        await _unitOfWork.SaveChangesAsync();
    }
}
