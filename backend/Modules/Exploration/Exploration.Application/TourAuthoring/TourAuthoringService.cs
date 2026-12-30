using AutoMapper;
using Exploration.Application.LocationSearches;
using Exploration.Application.Tours;
using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Application.TourAuthoring;

public sealed class TourAuthoringService
{
    private readonly ITourRepository _tourRepository;
    private readonly ILocationSearchRepository _locationSearchRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TourAuthoringService(
        ITourRepository tourRepository,
        ILocationSearchRepository locationSearchRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _tourRepository = tourRepository;
        _locationSearchRepository = locationSearchRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<TourDto> CreateAsync(Guid authorId, CreateTourDto dto)
    {
        var groupSize = new GroupSize(dto.RecommendedGroupSize.Min, dto.RecommendedGroupSize.Max);
        var tour = new Tour(authorId, dto.Name, dto.Description, dto.Difficulty, dto.Tags, groupSize);

        _tourRepository.Add(tour);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<TourDto>(tour);
    }

    public async Task<TourDto> CreateFromZoneAsync(Guid authorId, CreateTourFromZoneDto dto)
    {
        var zone = new Zone(dto.Row, dto.Column);
        var period = new Period(dto.From, dto.To);
        var groupSize = new GroupSize(dto.Tour.RecommendedGroupSize.Min, dto.Tour.RecommendedGroupSize.Max);

        var searches = await _locationSearchRepository.GetInBoundsAsync(zone.Bounds(), period);
        var tour = TourFromZoneCreator.Create(zone, period, searches,
            authorId, dto.Tour.Name, dto.Tour.Description, dto.Tour.Difficulty, dto.Tour.Tags, groupSize);

        _tourRepository.Add(tour);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<TourDto>(tour);
    }

    public async Task AddTransportTimeAsync(Guid tourId, Guid authorId, TransportTimeDto dto)
    {
        var tour = await GetOwnedTourAsync(tourId, authorId);

        tour.AddTransportTime(dto.Transport, dto.Minutes);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ArchiveAsync(Guid tourId, Guid authorId)
    {
        var tour = await GetOwnedTourAsync(tourId, authorId);

        tour.Archive();
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ReactivateAsync(Guid tourId, Guid authorId)
    {
        var tour = await GetOwnedTourAsync(tourId, authorId);

        tour.Reactivate();
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ChangeRecommendedGroupSizeAsync(Guid tourId, Guid authorId, GroupSizeDto dto)
    {
        var tour = await GetOwnedTourAsync(tourId, authorId);

        tour.ChangeRecommendedGroupSize(new GroupSize(dto.Min, dto.Max));
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Tour> GetOwnedTourAsync(Guid tourId, Guid authorId)
    {
        var tour = await _tourRepository.GetByIdAsync(tourId);
        if (tour is null || tour.AuthorId != authorId)
        {
            throw new NotFoundException($"Tour {tourId} does not exist.");
        }
        return tour;
    }
}
