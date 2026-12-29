namespace Exploration.Application.TourExecutions;

// A tourist who has at least one execution of a tour, and whether any of them was completed.
public sealed record StartedTourDto(Guid TourId, Guid TouristId, bool Completed);
