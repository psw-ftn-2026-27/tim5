using Payment.Application.EarningEntries;
using Payment.Application.EarningsStatements;
using Payment.Domain.EarningsStatements;
using Shared.Jobs.Contracts;

namespace Payment.Application.StatementIssuing;

// Runs twice a day and always issues the statements of the previous month, so a missed day catches up
// and a repeated run issues nothing new. (24 hours is not used: the platform turns it into a CRON Hangfire rejects.)
public sealed class StatementIssuingJobHandler : IPeriodicJobHandler
{
    public const string JobKind = "payment.statement-issuing";
    public static readonly TimeSpan Interval = TimeSpan.FromHours(12);

    private readonly IEarningEntryRepository _earningEntryRepository;
    private readonly IEarningsStatementRepository _earningsStatementRepository;
    private readonly StatementIssuer _statementIssuer;
    private readonly IUnitOfWork _unitOfWork;

    public StatementIssuingJobHandler(
        IEarningEntryRepository earningEntryRepository,
        IEarningsStatementRepository earningsStatementRepository,
        StatementIssuer statementIssuer,
        IUnitOfWork unitOfWork)
    {
        _earningEntryRepository = earningEntryRepository;
        _earningsStatementRepository = earningsStatementRepository;
        _statementIssuer = statementIssuer;
        _unitOfWork = unitOfWork;
    }

    public string Kind => JobKind;

    public async Task ExecuteAsync()
    {
        var period = Period.Of(DateTime.UtcNow).Previous();
        var entries = await _earningEntryRepository.GetByPeriodAsync(period);
        var existingStatements = await _earningsStatementRepository.GetByPeriodAsync(period);

        foreach (var statement in _statementIssuer.Issue(period, entries, existingStatements))
        {
            _earningsStatementRepository.Add(statement);
        }

        await _unitOfWork.SaveChangesAsync();
    }
}
