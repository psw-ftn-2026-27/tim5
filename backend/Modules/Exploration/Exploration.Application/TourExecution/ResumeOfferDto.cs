namespace Exploration.Application.TourExecution;

public sealed record ResumeOfferDto(int CompletedKeyPointCount, int KeyPointCount, DateTime ResumableUntil);
