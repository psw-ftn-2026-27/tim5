using Games.Application.TreasureHuntAttempts;
using Shared.Domain.Exceptions;
using Shared.Jobs.Contracts;

namespace Games.Application.TreasureHuntPlaying;

public sealed class TreasureHuntAttemptExpiryJobHandler : IJobHandler
{
    public const string AttemptExpiryKind = "games.hunt-attempt-expiry";

    private readonly ITreasureHuntAttemptRepository _attemptRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TreasureHuntAttemptExpiryJobHandler(ITreasureHuntAttemptRepository attemptRepository, IUnitOfWork unitOfWork)
    {
        _attemptRepository = attemptRepository;
        _unitOfWork = unitOfWork;
    }

    public string Kind => AttemptExpiryKind;

    // The subject is the attempt. A late or repeated run is safe, because Expire changes only a started attempt past its deadline.
    public async Task ExecuteAsync(Guid subjectId)
    {
        var attempt = await _attemptRepository.GetByIdAsync(subjectId);
        if (attempt is null)
        {
            throw new NotFoundException("The treasure hunt attempt no longer exists.");
        }

        attempt.Expire(DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }
}
