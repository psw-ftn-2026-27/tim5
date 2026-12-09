using Exploration.Application.Tours;
using Exploration.Domain.Tours;

namespace Exploration.Application.TourAuthoring;

// ExecutionCount and CompletionPercentage are null for a draft tour; CompletionPercentage is also null for a tour without executions.
public sealed record TourWithIndicatorsDto(
    Guid Id,
    Guid AuthorId,
    string Name,
    string Description,
    TourDifficulty Difficulty,
    List<string> Tags,
    TourStatus Status,
    DateTime? PublishedAt,
    DateTime? ArchivedAt,
    GroupSizeDto? RecommendedGroupSize,
    List<TransportTimeDto> TransportTimes,
    int? ExecutionCount,
    double? CompletionPercentage);
