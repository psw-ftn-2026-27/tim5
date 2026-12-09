using Games.Application.Quizzes;
using Games.Application.TreasureHuntAttempts;
using Games.Application.TreasureHuntPlaying;
using Games.Domain.TreasureHuntAttempts;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.TreasureHuntAttempts;

internal sealed class TreasureHuntAttemptReadRepository : ITreasureHuntAttemptReadRepository
{
    private readonly GamesDbContext _dbContext;

    public TreasureHuntAttemptReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // An attempt is started only in a published hunt, which always has a quiz.
    public Task<HuntAttemptDto?> GetStartedAsync(Guid huntId, Guid userId)
    {
        return _dbContext.TreasureHuntAttempts
            .Where(attempt => attempt.HuntId == huntId && attempt.UserId == userId && attempt.Status == AttemptStatus.Started)
            .Join(
                _dbContext.TreasureHunts,
                attempt => attempt.HuntId,
                hunt => hunt.Id,
                (attempt, hunt) => new HuntAttemptDto(
                    hunt.Id,
                    hunt.Name,
                    attempt.StartedAt,
                    new ActiveHuntQuizDto(
                        hunt.Quiz!.Name,
                        hunt.Quiz.Instructions,
                        new LocationDto(hunt.Quiz.Location.Latitude, hunt.Quiz.Location.Longitude))))
            .FirstOrDefaultAsync();
    }
}
