using Games.Application.HuntRaces;
using Games.Application.TreasureHunts;
using Games.Domain.HuntRaces;
using Shared.Domain.Exceptions;

namespace Games.Application.RaceScheduling;

public sealed class RaceSchedulingService
{
    private readonly IHuntRaceRepository _raceRepository;
    private readonly ITreasureHuntRepository _huntRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RaceSchedulingService(
        IHuntRaceRepository raceRepository,
        ITreasureHuntRepository huntRepository,
        IUnitOfWork unitOfWork)
    {
        _raceRepository = raceRepository;
        _huntRepository = huntRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task ScheduleAsync(RaceInputDto dto)
    {
        var hunt = await _huntRepository.GetByIdAsync(dto.HuntId);
        if (hunt is null)
        {
            throw new NotFoundException("The treasure hunt no longer exists.");
        }
        var racesOfHunt = await _raceRepository.GetByHuntAsync(dto.HuntId);

        var race = RaceScheduler.Schedule(
            hunt, racesOfHunt, dto.Name, new RaceSchedule(dto.StartsAt, dto.DurationInMinutes), dto.MaxTeams, DateTime.UtcNow);
        _raceRepository.Add(race);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ChangeAsync(Guid raceId, RaceChangeDto dto)
    {
        var race = await GetRaceAsync(raceId);
        var racesOfHunt = await _raceRepository.GetByHuntAsync(race.HuntId);

        RaceScheduler.Reschedule(
            race, racesOfHunt, dto.Name, new RaceSchedule(dto.StartsAt, dto.DurationInMinutes), dto.MaxTeams, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task CancelAsync(Guid raceId)
    {
        var race = await GetRaceAsync(raceId);

        race.Cancel();
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<HuntRace> GetRaceAsync(Guid raceId)
    {
        var race = await _raceRepository.GetByIdAsync(raceId);
        if (race is null)
        {
            throw new NotFoundException("The race no longer exists.");
        }

        return race;
    }
}
