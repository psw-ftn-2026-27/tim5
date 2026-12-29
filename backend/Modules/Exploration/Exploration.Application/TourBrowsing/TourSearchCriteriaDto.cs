using Exploration.Domain.Tours;

namespace Exploration.Application.TourBrowsing;

// The location is chosen when both coordinates are given; without them the radius has no effect.
public sealed record TourSearchCriteriaDto(
    string? Name,
    List<TourDifficulty>? Difficulties,
    List<string>? Tags,
    List<TransportMode>? Transports,
    int? MinPrice = null,
    int? MaxPrice = null,
    TourSortOrder Sort = TourSortOrder.Newest,
    double? Latitude = null,
    double? Longitude = null,
    double? RadiusInKm = null);
