using Payment.Application.EarningsStatements;
using Payment.Application.Wallets;
using Payment.Domain.EarningsStatements;
using Payment.Domain.Wallets;
using Shared.Domain.Exceptions;

namespace Payment.Application.PayoutReviewing;

public sealed class PayoutReviewingService
{
    private readonly IEarningsStatementRepository _earningsStatementRepository;
    private readonly IWalletRepository _walletRepository;
    private readonly PayoutApprover _payoutApprover;
    private readonly IUnitOfWork _unitOfWork;

    public PayoutReviewingService(
        IEarningsStatementRepository earningsStatementRepository,
        IWalletRepository walletRepository,
        PayoutApprover payoutApprover,
        IUnitOfWork unitOfWork)
    {
        _earningsStatementRepository = earningsStatementRepository;
        _walletRepository = walletRepository;
        _payoutApprover = payoutApprover;
        _unitOfWork = unitOfWork;
    }

    public async Task ApprovePayoutAsync(Guid administratorId, Guid statementId)
    {
        var statement = await GetStatementAsync(statementId);

        // An author who has never had a wallet gets one with the first payout.
        var existingWallet = await _walletRepository.GetByTouristAsync(statement.AuthorId);
        var wallet = existingWallet ?? new Wallet(statement.AuthorId);
        _payoutApprover.Approve(statement, wallet, administratorId, DateTime.UtcNow);
        if (existingWallet is null)
        {
            _walletRepository.Add(wallet);
        }

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RejectPayoutAsync(Guid statementId, RejectPayoutDto dto)
    {
        var statement = await GetStatementAsync(statementId);

        statement.RejectPayout(dto.Reason);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<EarningsStatement> GetStatementAsync(Guid statementId)
    {
        return await _earningsStatementRepository.GetByIdAsync(statementId)
            ?? throw new NotFoundException($"Earnings statement {statementId} does not exist.");
    }
}
