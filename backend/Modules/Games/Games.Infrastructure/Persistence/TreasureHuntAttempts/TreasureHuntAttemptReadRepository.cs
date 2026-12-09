using Games.Application.Quizzes;
using Games.Application.TreasureHuntAttempts;
using Games.Application.TreasureHuntPlaying;
using Games.Application.UploadedImages;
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

    // An attempt is started only in a published hunt, which always has a quiz. The quiz's questions carry only
    // the answer texts, and the active location challenge only the photos of its hidden points, never their locations.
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
                    attempt.SolvedChallengeCount == 0
                        ? new ActiveHuntQuizDto(
                            hunt.Quiz!.Name,
                            hunt.Quiz.Instructions,
                            new LocationDto(hunt.Quiz.Location.Latitude, hunt.Quiz.Location.Longitude),
                            hunt.Quiz.Questions
                                .Select(question => new HuntQuizQuestionDto(
                                    question.Text,
                                    question.Answers.Select(answer => answer.Text).ToList()))
                                .ToList())
                        : null,
                    hunt.LocationChallenges
                        .Where(challenge => challenge.OrderNumber == attempt.SolvedChallengeCount)
                        .Select(challenge => new ActiveHuntLocationChallengeDto(
                            challenge.Name,
                            new LocationDto(challenge.StartLocation.Latitude, challenge.StartLocation.Longitude),
                            attempt.AreaRadius!.Value,
                            challenge.HiddenPoints.Select(point => ImageAddress.For(point.ImageId)).ToList()))
                        .FirstOrDefault()))
            .FirstOrDefaultAsync();
    }
}
