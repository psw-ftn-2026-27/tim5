using Exploration.Application.Tours;
using Exploration.Domain.Tours;

namespace Exploration.Application.TourBrowsing;

// Price comes from the Payment module: null means the tour is not for sale, 0 means it is free.
// StartLocation is the location of the tour's first key point, where its map pin goes.
public sealed record PublishedTourDto(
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
    int? Price,
    LocationDto? StartLocation);
