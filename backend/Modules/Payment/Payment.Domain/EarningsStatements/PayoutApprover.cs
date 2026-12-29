using Payment.Domain.Wallets;

namespace Payment.Domain.EarningsStatements;

public sealed class PayoutApprover
{
    // The statement is approved first, so a statement that cannot be approved pays nothing into the wallet.
    public void Approve(EarningsStatement statement, Wallet wallet, Guid administratorId, DateTime now)
    {
        statement.ApprovePayout(now);
        wallet.RecordPayout(statement.Id, new Amount(statement.Total), administratorId, now);
    }
}
