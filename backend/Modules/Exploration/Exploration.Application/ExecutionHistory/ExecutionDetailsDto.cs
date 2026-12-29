using Exploration.Application.Tours;
using Exploration.Domain.TourExecutions;

namespace Exploration.Application.ExecutionHistory;

// The planned path and the missed key points are empty whenever the rules do not allow showing them.
public sealed record ExecutionDetailsDto(
    Guid Id,
    Guid TourId,
    string TourName,
    TourExecutionStatus Status,
    DateTime StartedAt,
    double DurationInMinutes,
    decimal CompletionPercentage,
    List<LocationDto> ActualPath,
    double? DistanceCoveredInMeters,
    List<ReachedKeyPointDto> ReachedKeyPoints,
    List<LocationDto> PlannedPath,
    List<MissedKeyPointDto> MissedKeyPoints);
