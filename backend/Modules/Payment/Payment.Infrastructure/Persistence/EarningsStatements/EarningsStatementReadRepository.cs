using Microsoft.EntityFrameworkCore;
using Payment.Application.EarningsStatements;
using Payment.Application.EarningsTracking;

namespace Payment.Infrastructure.Persistence.EarningsStatements;

internal sealed class EarningsStatementReadRepository : IEarningsStatementReadRepository
{
    private readonly PaymentDbContext _dbContext;

    public EarningsStatementReadRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<StatementSummaryDto>> GetByAuthorAsync(Guid authorId)
    {
        return await _dbContext.EarningsStatements
            .Where(statement => statement.AuthorId == authorId)
            .OrderByDescending(statement => statement.Period.Year)
            .ThenByDescending(statement => statement.Period.Month)
            .Select(statement => new StatementSummaryDto(
                statement.Id,
                statement.Period.Year,
                statement.Period.Month,
                statement.Total,
                statement.Status))
            .ToListAsync();
    }

    public async Task<StatementDto?> GetByIdForAuthorAsync(Guid id, Guid authorId)
    {
        var statement = await _dbContext.EarningsStatements
            .Where(statement => statement.Id == id && statement.AuthorId == authorId)
            .Select(statement => new
            {
                statement.Id,
                statement.Period.Year,
                statement.Period.Month,
                statement.Total,
                statement.Status,
                statement.RejectionReason,
                statement.EntryIds
            })
            .FirstOrDefaultAsync();
        if (statement is null)
        {
            return null;
        }

        var entries = await _dbContext.EarningEntries
            .Where(entry => statement.EntryIds.Contains(entry.Id))
            .OrderBy(entry => entry.PurchasedAt)
            .Select(entry => new
            {
                entry.Id,
                entry.PurchaseId,
                entry.ProductId,
                entry.BundleId,
                entry.FullPrice,
                entry.PaidPrice,
                entry.DiscountId,
                entry.CouponId,
                Commission = entry.Commission.Value,
                entry.AuthorShare,
                entry.PlatformShare,
                entry.PurchasedAt
            })
            .ToListAsync();

        var productIds = entries.Select(entry => entry.ProductId).Distinct().ToList();
        var productNames = await _dbContext.Products
            .Where(product => productIds.Contains(product.EntityId))
            .ToDictionaryAsync(product => product.EntityId, product => product.Name);

        var entryDtos = entries
            .Select(entry => new EarningEntryDto(
                entry.Id,
                entry.PurchaseId,
                entry.ProductId,
                productNames.GetValueOrDefault(entry.ProductId, ""),
                entry.BundleId,
                entry.FullPrice,
                entry.PaidPrice,
                entry.DiscountId,
                entry.CouponId,
                entry.Commission,
                entry.AuthorShare,
                entry.PlatformShare,
                entry.PurchasedAt))
            .ToList();

        return new StatementDto(
            statement.Id,
            statement.Year,
            statement.Month,
            statement.Total,
            statement.Status,
            statement.RejectionReason,
            entryDtos);
    }
}
