namespace Exploration.Application.TourAuthoring;

// The zone is a square of the demand grid, and the period is the one it was highlighted in.
public sealed record CreateTourFromZoneDto(
    int Row,
    int Column,
    DateOnly From,
    DateOnly To,
    CreateTourDto Tour);
