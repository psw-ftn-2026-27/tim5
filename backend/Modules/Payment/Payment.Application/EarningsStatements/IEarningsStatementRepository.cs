using Payment.Domain.EarningsStatements;

namespace Payment.Application.EarningsStatements;

public interface IEarningsStatementRepository
{
    Task<EarningsStatement?> GetByIdAsync(Guid id);
    Task<List<EarningsStatement>> GetByPeriodAsync(Period period);
    void Add(EarningsStatement statement);
}
