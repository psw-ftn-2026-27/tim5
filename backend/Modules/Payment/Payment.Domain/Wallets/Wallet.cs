using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Payment.Domain.Wallets;

public sealed class Wallet : AggregateRoot
{
    public Guid TouristId { get; private set; }
    public int Balance { get; private set; }
    private readonly List<Transaction> _transactions = [];
    public IReadOnlyList<Transaction> Transactions => _transactions;

    private Wallet() { }

    public Wallet(Guid touristId) : base(Guid.NewGuid())
    {
        TouristId = touristId;
        Balance = 0;
    }

    public void Deposit(Amount amount, Guid administratorId)
    {
        if (amount.Value == 0)
        {
            throw new DomainException("A deposit must be a positive whole number of EC.");
        }

        var transaction = new Transaction(TransactionType.Deposit, amount, administratorId, null, null, DateTime.UtcNow);

        _transactions.Add(transaction);
        Balance += transaction.Amount.Value;
    }

    public void Purchase(IReadOnlyList<PurchaseItem> items, DateTime now)
    {
        var total = items.Sum(item => item.Price.Value);
        if (Balance < total)
        {
            throw new DomainException("The wallet does not have enough EC for the purchase.");
        }

        foreach (var item in items)
        {
            _transactions.Add(new Transaction(TransactionType.Purchase, item.Price, null, item.EntityId, item.Name, now));
        }

        Balance -= total;
    }

    public void PurchaseGiftCard(Guid giftCardId, Amount amount, DateTime now)
    {
        if (Balance < amount.Value)
        {
            throw new DomainException("The wallet does not have enough EC for the gift card.");
        }

        _transactions.Add(new Transaction(
            TransactionType.GiftCardPurchase,
            amount,
            null,
            null,
            null,
            now,
            giftCardId));

        Balance -= amount.Value;
    }

    public void RecordPayout(Guid statementId, Amount amount, Guid administratorId, DateTime now)
    {
        _transactions.Add(new Transaction(
            TransactionType.Payout,
            amount,
            administratorId,
            null,
            null,
            now,
            statementId: statementId));

        Balance += amount.Value;
    }

    public void Reverse(Guid transactionId, Guid administratorId, DateTime now)
    {
        var transaction = _transactions.FirstOrDefault(transaction => transaction.Id == transactionId)
            ?? throw new NotFoundException($"Deposit {transactionId} does not exist.");

        if (Balance - transaction.Amount.Value < 0)
        {
            throw new DomainException("The reversal would make the balance negative.");
        }

        transaction.Reverse(administratorId, now);
        Balance -= transaction.Amount.Value;
    }
}
