using Microsoft.EntityFrameworkCore;
using Payment.Application.EarningsStatements;
using Payment.Domain.EarningsStatements;

namespace Payment.Infrastructure.Persistence.EarningsStatements;

internal sealed class EarningsStatementRepository : IEarningsStatementRepository
{
    private readonly PaymentDbContext _dbContext;

    public EarningsStatementRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<EarningsStatement?> GetByIdAsync(Guid id)
    {
        return _dbContext.EarningsStatements.FirstOrDefaultAsync(statement => statement.Id == id);
    }

    public Task<List<EarningsStatement>> GetByPeriodAsync(Period period)
    {
        return _dbContext.EarningsStatements
            .Where(statement => statement.Period.Year == period.Year && statement.Period.Month == period.Month)
            .ToListAsync();
    }

    public void Add(EarningsStatement statement)
    {
        _dbContext.EarningsStatements.Add(statement);
    }
}
