using Games.Application.DeadlineTracking;
using Games.Application.LeaderboardViewing;
using Games.Application.ProgressViewing;
using Games.Application.Quizzes;
using Games.Application.TreasureHuntAttempts;
using Games.Application.TreasureHuntPlaying;
using Games.Application.TreasureHunts;
using Games.Application.UploadedImages;
using Games.Contracts;
using Games.Domain.TreasureHuntAttempts;
using Microsoft.EntityFrameworkCore;
using Shared.Domain;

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
                            challenge.OrderNumber,
                            hunt.LocationChallenges.Count,
                            new LocationDto(challenge.StartLocation.Latitude, challenge.StartLocation.Longitude),
                            attempt.AreaRadius!.Value,
                            challenge.HiddenPoints
                                .Select(point => new HuntHiddenPointPhotoDto(
                                    ImageAddress.For(point.ImageId),
                                    attempt.DiscoveredPointIds.Contains(point.Id)))
                                .ToList()))
                        .FirstOrDefault()))
            .FirstOrDefaultAsync();
    }

    // A user completes a hunt at most once. The titles are matched by the time of the hunt's XP gain, which is the
    // completion time: the gain and the titles are stored in the same JSON, so their times have the same precision.
    public async Task<TreasureDto?> GetTreasureAsync(Guid huntId, Guid userId)
    {
        var completed = await _dbContext.TreasureHuntAttempts
            .Where(attempt => attempt.HuntId == huntId && attempt.UserId == userId && attempt.Status == AttemptStatus.Completed)
            .Join(
                _dbContext.TreasureHunts,
                attempt => attempt.HuntId,
                hunt => hunt.Id,
                (attempt, hunt) => new { hunt.Name, attempt.StartedAt, attempt.CompletedAt, hunt.Xp })
            .FirstOrDefaultAsync();
        if (completed is null)
        {
            return null;
        }

        var progresses = _dbContext.PlayerProgresses.Where(progress => progress.UserId == userId);
        var completionTime = await progresses
            .SelectMany(progress => progress.XpGains)
            .Where(gain => gain.Source == HuntLocationChecker.XpSource && gain.SourceId == huntId)
            .Select(gain => (DateTime?)gain.EarnedAt)
            .FirstOrDefaultAsync();
        var titles = await progresses
            .SelectMany(progress => progress.AchievedTitles)
            .Where(achieved => achieved.AchievedAt == completionTime)
            .OrderBy(achieved => achieved.Title.XpThreshold)
            .Select(achieved => achieved.Title.Name)
            .ToListAsync();

        return new TreasureDto(
            completed.Name,
            (completed.CompletedAt!.Value - completed.StartedAt).TotalMinutes,
            completed.Xp,
            titles);
    }

    // Null when the hunt does not exist. The shortest duration first and, for the same duration, the earlier
    // completion, as TreasureHuntArchiver ranks them; the ID keeps the order stable across pages.
    // The username is left empty here; it comes from Identity.
    public async Task<LeaderboardDto?> GetLeaderboardAsync(Guid huntId, int page, int pageSize)
    {
        var huntName = await _dbContext.TreasureHunts
            .Where(hunt => hunt.Id == huntId)
            .Select(hunt => hunt.Name)
            .FirstOrDefaultAsync();
        if (huntName is null)
        {
            return null;
        }

        var completed = _dbContext.TreasureHuntAttempts
            .Where(attempt => attempt.HuntId == huntId && attempt.Status == AttemptStatus.Completed);

        var totalCount = await completed.CountAsync();
        var rows = await completed
            .OrderBy(attempt => attempt.CompletedAt - attempt.StartedAt)
            .ThenBy(attempt => attempt.CompletedAt)
            .ThenBy(attempt => attempt.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(attempt => new { attempt.UserId, attempt.StartedAt, CompletedAt = attempt.CompletedAt!.Value })
            .ToListAsync();
        var items = rows
            .Select(row => new LeaderboardEntryDto(
                row.UserId,
                null,
                (row.CompletedAt - row.StartedAt).TotalMinutes,
                row.CompletedAt))
            .ToList();

        return new LeaderboardDto(huntName, new PageResult<LeaderboardEntryDto>(items, totalCount));
    }

    // A started attempt whose deadline has passed waits only for its expiry job, so it is left out. While the quiz
    // is active no location challenge has the order number 0, so the active challenge has no points.
    public Task<List<HuntAttemptDeadlineDto>> GetStartedAttemptDeadlinesAsync(Guid userId, DateTime now)
    {
        return _dbContext.TreasureHuntAttempts
            .Where(attempt => attempt.UserId == userId && attempt.Status == AttemptStatus.Started && attempt.ExpiresAt > now)
            .Join(
                _dbContext.TreasureHunts,
                attempt => attempt.HuntId,
                hunt => hunt.Id,
                (attempt, hunt) => new HuntAttemptDeadlineDto(
                    attempt.Id,
                    hunt.Id,
                    hunt.Name,
                    attempt.ExpiresAt,
                    attempt.SolvedChallengeCount,
                    hunt.LocationChallenges.Count,
                    attempt.DiscoveredPointIds.Count,
                    hunt.LocationChallenges
                        .Where(challenge => challenge.OrderNumber == attempt.SolvedChallengeCount)
                        .Select(challenge => challenge.HiddenPoints.Count)
                        .FirstOrDefault()))
            .ToListAsync();
    }

    // The most recently awarded first. The name and the image are left empty here; ProgressViewingQueries derives them.
    public Task<List<BadgeDto>> GetBadgesAsync(Guid userId)
    {
        return _dbContext.TreasureHuntAttempts
            .Where(attempt => attempt.UserId == userId && attempt.Badge != null)
            .Join(
                _dbContext.TreasureHunts,
                attempt => attempt.HuntId,
                hunt => hunt.Id,
                (attempt, hunt) => new { attempt.Badge, HuntId = hunt.Id, HuntName = hunt.Name })
            .OrderByDescending(row => row.Badge!.AwardedAt)
            .Select(row => new BadgeDto(null, null, row.Badge!.Place, row.HuntId, row.HuntName, row.Badge.AwardedAt))
            .ToListAsync();
    }

    // Any attempt, in any state, means the user started the hunt; a completed one means they completed it.
    public Task<List<HuntUsageDto>> GetUsageAsync(IReadOnlyCollection<Guid> huntIds)
    {
        return _dbContext.TreasureHuntAttempts
            .Where(attempt => huntIds.Contains(attempt.HuntId))
            .GroupBy(attempt => new { attempt.HuntId, attempt.UserId })
            .Select(attempts => new HuntUsageDto(
                attempts.Key.HuntId,
                attempts.Key.UserId,
                attempts.Any(attempt => attempt.Status == AttemptStatus.Completed)))
            .ToListAsync();
    }
}
