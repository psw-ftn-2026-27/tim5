using Games.Application.Quizzes;
using Games.Application.RaceScheduling;
using Games.Application.TreasureHuntAuthoring;
using Games.Application.TreasureHuntBrowsing;
using Games.Application.TreasureHunts;
using Games.Application.UploadedImages;
using Games.Contracts;
using Games.Domain.SocialChallenges;
using Games.Domain.TreasureHuntAttempts;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.TreasureHunts;

internal sealed class TreasureHuntReadRepository : ITreasureHuntReadRepository
{
    private readonly GamesDbContext _dbContext;

    public TreasureHuntReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<TreasureHuntSummaryDto>> GetAllAsync()
    {
        return _dbContext.TreasureHunts
            .Select(hunt => new TreasureHuntSummaryDto(
                hunt.Id,
                hunt.Name,
                hunt.Xp,
                (hunt.Quiz == null ? 0 : 1) + hunt.LocationChallenges.Count,
                hunt.Status))
            .ToListAsync();
    }

    public Task<TreasureHuntDto?> GetByIdAsync(Guid id)
    {
        return _dbContext.TreasureHunts
            .Where(hunt => hunt.Id == id)
            .Select(hunt => new TreasureHuntDto(
                hunt.Id,
                hunt.Name,
                hunt.Description,
                hunt.Xp,
                hunt.Status,
                hunt.Quiz == null
                    ? null
                    : new HuntQuizDto(
                        hunt.Quiz.Id,
                        hunt.Quiz.Name,
                        hunt.Quiz.Instructions,
                        new LocationDto(hunt.Quiz.Location.Latitude, hunt.Quiz.Location.Longitude),
                        hunt.Quiz.Questions
                            .Select(question => new QuestionDto(
                                question.Text,
                                question.Answers
                                    .Select(answer => new AnswerDto(answer.Text, answer.IsCorrect))
                                    .ToList()))
                            .ToList()),
                hunt.LocationChallenges
                    .OrderBy(challenge => challenge.OrderNumber)
                    .Select(challenge => new HuntLocationChallengeSummaryDto(
                        challenge.Id,
                        challenge.Name,
                        challenge.OrderNumber,
                        new LocationDto(challenge.StartLocation.Latitude, challenge.StartLocation.Longitude)))
                    .ToList()))
            .FirstOrDefaultAsync();
    }

    public Task<HuntLocationChallengeDto?> GetLocationChallengeAsync(Guid huntId, Guid challengeId)
    {
        return _dbContext.TreasureHunts
            .Where(hunt => hunt.Id == huntId)
            .SelectMany(hunt => hunt.LocationChallenges
                .Where(challenge => challenge.Id == challengeId)
                .Select(challenge => new HuntLocationChallengeDto(
                    challenge.Id,
                    challenge.Name,
                    challenge.OrderNumber,
                    new LocationDto(challenge.StartLocation.Latitude, challenge.StartLocation.Longitude),
                    challenge.HiddenPoints
                        .Select(point => new HuntHiddenPointDto(
                            point.Id,
                            point.ImageId,
                            ImageAddress.For(point.ImageId),
                            new LocationDto(point.Location.Latitude, point.Location.Longitude)))
                        .ToList(),
                    hunt.Status)))
            .FirstOrDefaultAsync();
    }

    public Task<List<PublishedTreasureHuntDto>> GetPublishedAsync(Guid userId)
    {
        return _dbContext.TreasureHunts
            .Where(hunt => hunt.Status == ChallengeStatus.Published)
            .Select(hunt => new PublishedTreasureHuntDto(
                hunt.Id,
                hunt.Name,
                hunt.Description,
                hunt.Xp,
                _dbContext.TreasureHuntAttempts
                    .Where(attempt => attempt.HuntId == hunt.Id && attempt.UserId == userId)
                    .OrderByDescending(attempt => attempt.StartedAt)
                    .Select(attempt => (AttemptStatus?)attempt.Status)
                    .FirstOrDefault()))
            .ToListAsync();
    }

    public Task<TreasureHuntOverviewDto?> GetOverviewAsync(Guid huntId, Guid userId)
    {
        return _dbContext.TreasureHunts
            .Where(hunt => hunt.Id == huntId)
            .Select(hunt => new TreasureHuntOverviewDto(
                hunt.Id,
                hunt.Name,
                hunt.Description,
                hunt.Xp,
                hunt.Quiz == null
                    ? null
                    : new LocationDto(hunt.Quiz.Location.Latitude, hunt.Quiz.Location.Longitude),
                _dbContext.TreasureHuntAttempts
                    .Where(attempt => attempt.HuntId == hunt.Id && attempt.UserId == userId)
                    .OrderByDescending(attempt => attempt.StartedAt)
                    .Select(attempt => (AttemptStatus?)attempt.Status)
                    .FirstOrDefault()))
            .FirstOrDefaultAsync();
    }

    public Task<List<Guid>> GetUnpublishedIdsAsync(IReadOnlyCollection<Guid> huntIds)
    {
        return _dbContext.TreasureHunts
            .Where(hunt => huntIds.Contains(hunt.Id) && hunt.Status != ChallengeStatus.Published)
            .Select(hunt => hunt.Id)
            .ToListAsync();
    }

    public Task<List<HuntStartLocation>> GetStartLocationsAsync(IReadOnlyCollection<Guid> huntIds)
    {
        return _dbContext.TreasureHunts
            .Where(hunt => huntIds.Contains(hunt.Id) && hunt.Quiz != null)
            .Select(hunt => new HuntStartLocation(hunt.Id, hunt.Quiz!.Location.Latitude, hunt.Quiz.Location.Longitude))
            .ToListAsync();
    }

    public Task<List<SchedulableHuntDto>> GetSchedulableAsync()
    {
        return _dbContext.TreasureHunts
            .Where(hunt => hunt.Status == ChallengeStatus.Published)
            .OrderBy(hunt => hunt.Name)
            .Select(hunt => new SchedulableHuntDto(hunt.Id, hunt.Name))
            .ToListAsync();
    }
}
