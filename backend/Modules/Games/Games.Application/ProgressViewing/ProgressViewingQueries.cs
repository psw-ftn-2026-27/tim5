using Games.Application.PlayerProgresses;
using Games.Domain.PlayerProgresses;
using Shared.Domain;

namespace Games.Application.ProgressViewing;

public sealed class ProgressViewingQueries
{
    private readonly IPlayerProgressRepository _progressRepository;
    private readonly IPlayerProgressReadRepository _progressReadRepository;

    public ProgressViewingQueries(
        IPlayerProgressRepository progressRepository,
        IPlayerProgressReadRepository progressReadRepository)
    {
        _progressRepository = progressRepository;
        _progressReadRepository = progressReadRepository;
    }

    // Loads the aggregate because the titles are derived by the domain rule about thresholds.
    // A player who has not earned XP yet has no progress; a new, unsaved one gives 0 XP and Početnik.
    public async Task<PlayerProgressDto> GetProgressAsync(Guid userId)
    {
        var progress = await _progressRepository.GetByUserAsync(userId) ?? new PlayerProgress(userId);

        var nextTitle = progress.NextTitle is null
            ? null
            : new NextTitleDto(progress.NextTitle.Name, progress.NextTitle.XpThreshold - progress.TotalXp);
        var titleHistory = progress.AchievedTitles
            .Select(achieved => new AchievedTitleDto(achieved.Title.Name, achieved.AchievedAt))
            .ToList();

        return new PlayerProgressDto(progress.TotalXp, progress.CurrentTitle.Name, nextTitle, titleHistory);
    }

    public Task<PageResult<XpGainDto>> GetXpHistoryAsync(Guid userId, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        return _progressReadRepository.GetXpHistoryAsync(userId, page, pageSize);
    }
}
