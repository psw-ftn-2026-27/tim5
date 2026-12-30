using Exploration.Application.LocationSearches;
using Exploration.Application.TourBrowsing;
using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;

namespace Exploration.Application.LocationSearchRecording;

public sealed class LocationSearchRecordingService
{
    private readonly ILocationSearchRepository _locationSearchRepository;
    private readonly TourBrowsingQueries _browsingQueries;
    private readonly IUnitOfWork _unitOfWork;

    public LocationSearchRecordingService(
        ILocationSearchRepository locationSearchRepository,
        TourBrowsingQueries browsingQueries,
        IUnitOfWork unitOfWork)
    {
        _locationSearchRepository = locationSearchRepository;
        _browsingQueries = browsingQueries;
        _unitOfWork = unitOfWork;
    }

    // The result count is the total the search query finds with the same criteria, price included.
    public async Task RecordAsync(Guid explorerId, TourSearchCriteriaDto criteria)
    {
        var resultCount = (await _browsingQueries.GetPublishedAsync(criteria, 1, 1)).TotalCount;
        var lastSearch = await _locationSearchRepository.GetLastByExplorerAsync(explorerId);

        var search = LocationSearchRecorder.Record(
            lastSearch,
            explorerId,
            ToSearchArea(criteria),
            DateTime.UtcNow,
            criteria.Difficulties ?? [],
            criteria.Tags ?? [],
            ToPriceRange(criteria),
            resultCount,
            !string.IsNullOrWhiteSpace(criteria.Name));
        if (search is not null)
        {
            _locationSearchRepository.Add(search);
        }
        await _unitOfWork.SaveChangesAsync();
    }

    private static SearchArea? ToSearchArea(TourSearchCriteriaDto criteria)
    {
        if (criteria.Latitude is null || criteria.Longitude is null)
        {
            return null;
        }

        return new SearchArea(new Location(criteria.Latitude.Value, criteria.Longitude.Value), criteria.RadiusInKm ?? 0);
    }

    private static PriceRange? ToPriceRange(TourSearchCriteriaDto criteria)
    {
        if (criteria.MinPrice is null && criteria.MaxPrice is null)
        {
            return null;
        }

        return new PriceRange(criteria.MinPrice, criteria.MaxPrice);
    }
}
