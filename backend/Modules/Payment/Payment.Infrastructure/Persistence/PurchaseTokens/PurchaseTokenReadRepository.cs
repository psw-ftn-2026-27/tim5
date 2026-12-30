using Microsoft.EntityFrameworkCore;
using Payment.Application.Purchasing;
using Payment.Application.PurchaseTokens;
using Payment.Application.UsageReporting;
using Payment.Domain.Wallets;

namespace Payment.Infrastructure.Persistence.PurchaseTokens;

internal sealed class PurchaseTokenReadRepository : IPurchaseTokenReadRepository
{
    private readonly PaymentDbContext _dbContext;

    public PurchaseTokenReadRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> ExistsAsync(Guid touristId, Guid entityId)
    {
        return _dbContext.PurchaseTokens
            .AnyAsync(token => token.TouristId == touristId && token.EntityId == entityId);
    }

    public Task<List<PurchasedTourDto>> GetPurchasedToursAsync(Guid touristId)
    {
        var purchaseTransactions = _dbContext.Wallets
            .Where(wallet => wallet.TouristId == touristId)
            .SelectMany(wallet => wallet.Transactions)
            .Where(transaction => transaction.Type == TransactionType.Purchase);

        return _dbContext.PurchaseTokens
            .Where(token => token.TouristId == touristId)
            .Join(
                _dbContext.Products,
                token => token.EntityId,
                product => product.EntityId,
                (token, product) => new { Token = token, Product = product })
            .GroupJoin(
                purchaseTransactions,
                tokenProduct => (Guid?)tokenProduct.Token.EntityId,
                transaction => transaction.EntityId,
                (tokenProduct, transactions) => new { tokenProduct.Token, tokenProduct.Product, Transactions = transactions })
            .SelectMany(
                tokenProduct => tokenProduct.Transactions.DefaultIfEmpty(),
                (tokenProduct, transaction) => new
                {
                    tokenProduct.Token.EntityId,
                    Name = transaction == null ? tokenProduct.Product.Name : transaction.Name!,
                    tokenProduct.Token.PurchasedAt
                })
            .OrderByDescending(purchase => purchase.PurchasedAt)
            .Select(purchase => new PurchasedTourDto(purchase.EntityId, purchase.Name, purchase.PurchasedAt))
            .ToListAsync();
    }

    // One query loads the purchases of all the products across all the periods; each period is
    // then counted from the start of its first day up to the start of the day after its last one.
    public async Task<IReadOnlyList<int>> CountPurchasesAsync(IReadOnlyList<PurchasePeriodDto> periods)
    {
        if (periods.Count == 0)
        {
            return [];
        }

        var entityIds = periods.Select(period => period.EntityId).Distinct().ToList();
        var fromTime = ToStartOfDay(periods.Min(period => period.From));
        var untilTime = ToStartOfDay(periods.Max(period => period.To).AddDays(1));

        var purchases = await _dbContext.PurchaseTokens
            .Where(token => entityIds.Contains(token.EntityId) && token.PurchasedAt >= fromTime && token.PurchasedAt < untilTime)
            .Select(token => new { token.EntityId, token.PurchasedAt })
            .ToListAsync();

        return periods
            .Select(period => purchases.Count(purchase =>
                purchase.EntityId == period.EntityId
                && purchase.PurchasedAt >= ToStartOfDay(period.From)
                && purchase.PurchasedAt < ToStartOfDay(period.To.AddDays(1))))
            .ToList();
    }

    public async Task<IReadOnlyList<BuyerReadItemDto>> GetBuyersAsync(IReadOnlyCollection<Guid> entityIds)
    {
        return await _dbContext.PurchaseTokens
            .Where(token => entityIds.Contains(token.EntityId))
            .Select(token => new BuyerReadItemDto(token.EntityId, token.TouristId))
            .ToListAsync();
    }

    private static DateTime ToStartOfDay(DateOnly day) => day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
}
