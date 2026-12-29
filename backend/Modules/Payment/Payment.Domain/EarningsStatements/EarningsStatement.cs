using Payment.Domain.EarningEntries;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Payment.Domain.EarningsStatements;

public sealed class EarningsStatement : AggregateRoot
{
    public Guid AuthorId { get; private set; }
    public Period Period { get; private set; } = null!;
    private readonly List<Guid> _entryIds = [];
    public IReadOnlyList<Guid> EntryIds => _entryIds;
    public int Total { get; private set; }
    public EarningsStatementStatus Status { get; private set; }
    public string? RejectionReason { get; private set; }
    public DateTime? PaidAt { get; private set; }

    private EarningsStatement() { }

    // The entries and the total are written here only, so a statement never changes after it is issued.
    public EarningsStatement(Guid authorId, Period period, IReadOnlyList<EarningEntry> entries) : base(Guid.NewGuid())
    {
        AuthorId = authorId;
        Period = period;
        _entryIds.AddRange(entries.Select(entry => entry.Id));
        Total = entries.Sum(entry => entry.AuthorShare);
        Status = EarningsStatementStatus.Calculated;
    }

    public void RequestPayout(Guid authorId)
    {
        // Another author's statement is treated as one that does not exist.
        if (authorId != AuthorId)
        {
            throw new NotFoundException($"Earnings statement {Id} does not exist.");
        }

        if (Status is not (EarningsStatementStatus.Calculated or EarningsStatementStatus.Rejected))
        {
            throw new DomainException("A payout can be requested only for a calculated or rejected statement.");
        }

        if (Total == 0)
        {
            throw new DomainException("A payout cannot be requested for a statement of 0 EC.");
        }

        Status = EarningsStatementStatus.Requested;
    }

    // Paid is final: no method leads out of it.
    public void ApprovePayout(DateTime now)
    {
        EnsureRequested();

        Status = EarningsStatementStatus.Paid;
        PaidAt = now;
    }

    public void RejectPayout(string reason)
    {
        EnsureRequested();

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new DomainException("A payout can be rejected only with a reason.");
        }

        Status = EarningsStatementStatus.Rejected;
        RejectionReason = reason;
    }

    private void EnsureRequested()
    {
        if (Status != EarningsStatementStatus.Requested)
        {
            throw new DomainException("Only a requested payout can be approved or rejected.");
        }
    }
}
