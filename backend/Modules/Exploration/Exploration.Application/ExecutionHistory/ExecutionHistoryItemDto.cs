using Exploration.Domain.TourExecutions;

namespace Exploration.Application.ExecutionHistory;

public sealed record ExecutionHistoryItemDto(
    Guid Id,
    Guid TourId,
    string TourName,
    TourExecutionStatus Status,
    DateTime StartedAt,
    double DurationInMinutes,
    decimal CompletionPercentage,
    bool CanBeContinued);
