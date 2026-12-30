namespace Exploration.Application.DemandAnalytics;

public sealed record WeeklyDemandDto(DateOnly From, DateOnly To, int SearchCount);
