using Exploration.Application.LocationSearches;
using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;

namespace Exploration.Application.DemandAnalytics;

public sealed class DemandAnalyticsQueries
{
    private readonly ILocationSearchRepository _locationSearchRepository;

    public DemandAnalyticsQueries(ILocationSearchRepository locationSearchRepository)
    {
        _locationSearchRepository = locationSearchRepository;
    }

    public async Task<DemandDto> GetDemandAsync(double latitude, double longitude, double radiusInKm, DateOnly from, DateOnly to)
    {
        var area = new SearchArea(new Location(latitude, longitude), radiusInKm);
        var period = new Period(from, to);

        var searches = await _locationSearchRepository.GetInBoundsAsync(area.ZoneBounds(), period);
        var summary = DemandAnalysis.Analyze(area, period, searches);

        return new DemandDto(
            summary.SearchCount,
            summary.AverageResultCount,
            summary.TopDifficulties,
            summary.TopTags,
            summary.TopPriceRanges.Select(range => new PriceRangeDto(range.Min, range.Max)).ToList(),
            summary.HighlightedZones.Select(ToDto).ToList());
    }

    public async Task<ZoneDemandDto> GetZoneDemandAsync(int row, int column, DateOnly from, DateOnly to)
    {
        var zone = new Zone(row, column);
        var period = new Period(from, to);

        var searches = await _locationSearchRepository.GetInBoundsAsync(zone.Bounds(), period);
        var summary = DemandAnalysis.AnalyzeZone(zone, period, searches);

        return new ZoneDemandDto(
            summary.SearchCount,
            summary.TopTags,
            summary.TopDifficulties,
            summary.Weeks.Select(weekly => new WeeklyDemandDto(weekly.Week.From, weekly.Week.To, weekly.SearchCount)).ToList());
    }

    private static HighlightedZoneDto ToDto(ZoneDemand demand)
    {
        var bounds = demand.Zone.Bounds();
        return new HighlightedZoneDto(
            demand.Zone.Row,
            demand.Zone.Column,
            new GeoBoundsDto(bounds.MinLatitude, bounds.MaxLatitude, bounds.MinLongitude, bounds.MaxLongitude),
            demand.SearchCount,
            demand.AverageResultCount);
    }
}
