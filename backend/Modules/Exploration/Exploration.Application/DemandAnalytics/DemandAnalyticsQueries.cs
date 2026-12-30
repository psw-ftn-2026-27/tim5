using Exploration.Application.LocationSearches;
using Exploration.Application.Tours;
using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;

namespace Exploration.Application.DemandAnalytics;

public sealed class DemandAnalyticsQueries
{
    private readonly ILocationSearchRepository _locationSearchRepository;
    private readonly ITourRepository _tourRepository;

    public DemandAnalyticsQueries(ILocationSearchRepository locationSearchRepository, ITourRepository tourRepository)
    {
        _locationSearchRepository = locationSearchRepository;
        _tourRepository = tourRepository;
    }

    public async Task<DemandDto> GetDemandAsync(double latitude, double longitude, double radiusInKm, DateOnly from, DateOnly to)
    {
        var area = new SearchArea(new Location(latitude, longitude), radiusInKm);
        var period = new Period(from, to);

        var bounds = area.ZoneBounds();
        var searches = await _locationSearchRepository.GetInBoundsAsync(bounds, period);
        var tours = await _tourRepository.GetInBoundsAsync(bounds, period);
        var summary = DemandAnalysis.Analyze(area, period, searches, tours);

        return new DemandDto(
            summary.SearchCount,
            summary.AverageResultCount,
            summary.TopDifficulties,
            summary.TopTags,
            summary.TopPriceRanges.Select(range => new PriceRangeDto(range.Min, range.Max)).ToList(),
            summary.Zones.Select(ToDto).ToList());
    }

    public async Task<ZoneDemandDto> GetZoneDemandAsync(int row, int column, DateOnly from, DateOnly to)
    {
        var zone = new Zone(row, column);
        var period = new Period(from, to);

        var bounds = zone.Bounds();
        var searches = await _locationSearchRepository.GetInBoundsAsync(bounds, period);
        var tours = await _tourRepository.GetInBoundsAsync(bounds, period);
        var summary = DemandAnalysis.AnalyzeZone(zone, period, searches, tours);

        return new ZoneDemandDto(
            ToDto(bounds),
            summary.SearchCount,
            summary.TopTags,
            summary.TopDifficulties,
            summary.Weeks.Select(weekly => new WeeklyDemandDto(weekly.Week.From, weekly.Week.To, weekly.SearchCount)).ToList(),
            ToDto(summary.Coverage));
    }

    private static DemandZoneDto ToDto(ZoneDemand demand)
    {
        return new DemandZoneDto(
            demand.Status()!.Value,
            demand.Zone.Row,
            demand.Zone.Column,
            ToDto(demand.Zone.Bounds()),
            demand.SearchCount,
            demand.AverageResultCount,
            demand.Coverage?.PublishedAt,
            demand.Coverage?.SearchCountBefore,
            demand.Coverage?.SearchCountAfter);
    }

    private static GeoBoundsDto ToDto(GeoBounds bounds)
    {
        return new GeoBoundsDto(bounds.MinLatitude, bounds.MaxLatitude, bounds.MinLongitude, bounds.MaxLongitude);
    }

    private static ZoneCoverageDto? ToDto(ZoneCoverage? coverage)
    {
        if (coverage is null)
        {
            return null;
        }

        return new ZoneCoverageDto(coverage.TourName, coverage.PublishedAt, coverage.SearchCountBefore, coverage.SearchCountAfter);
    }
}
