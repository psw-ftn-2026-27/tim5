using Exploration.Domain.Tours;

namespace Exploration.Application.DemandAnalytics;

public sealed record ZoneDemandDto(
    int SearchCount,
    List<string> TopTags,
    List<TourDifficulty> TopDifficulties,
    List<WeeklyDemandDto> Weeks);
