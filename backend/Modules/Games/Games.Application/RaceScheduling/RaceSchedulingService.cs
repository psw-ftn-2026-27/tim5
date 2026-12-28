using Games.Application.HuntRaces;
using Games.Application.RacePlaying;
using Games.Application.TreasureHunts;
using Games.Domain.HuntRaces;
using Shared.Domain.Exceptions;
using Shared.Jobs.Contracts;

namespace Games.Application.RaceScheduling;

public sealed class RaceSchedulingService
{
    private readonly IHuntRaceRepository _raceRepository;
    private readonly ITreasureHuntRepository _huntRepository;
    private readonly IJobScheduler _jobScheduler;
    private readonly IUnitOfWork _unitOfWork;

    public RaceSchedulingService(
        IHuntRaceRepository raceRepository,
        ITreasureHuntRepository huntRepository,
        IJobScheduler jobScheduler,
        IUnitOfWork unitOfWork)
    {
        _raceRepository = raceRepository;
        _huntRepository = huntRepository;
        _jobScheduler = jobScheduler;
        _unitOfWork = unitOfWork;
    }

    // The race starts and finishes through its start and finish jobs.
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
        await ScheduleJobsAsync(race);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ChangeAsync(Guid raceId, RaceChangeDto dto)
    {
        var race = await GetRaceAsync(raceId);
        var racesOfHunt = await _raceRepository.GetByHuntAsync(race.HuntId);

        RaceScheduler.Reschedule(
            race, racesOfHunt, dto.Name, new RaceSchedule(dto.StartsAt, dto.DurationInMinutes), dto.MaxTeams, DateTime.UtcNow);
        await ScheduleJobsAsync(race);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task CancelAsync(Guid raceId)
    {
        var race = await GetRaceAsync(raceId);

        race.Cancel();
        await _jobScheduler.CancelJobAsync(RaceStartJobHandler.RaceStartKind, race.Id);
        await _jobScheduler.CancelJobAsync(RaceFinishJobHandler.RaceFinishKind, race.Id);
        await _unitOfWork.SaveChangesAsync();
    }

    // Schedules both jobs of a new race, or moves them to the race's new times.
    private async Task ScheduleJobsAsync(HuntRace race)
    {
        await _jobScheduler.ScheduleJobAsync(RaceStartJobHandler.RaceStartKind, race.Id, race.Schedule.StartsAt);
        await _jobScheduler.ScheduleJobAsync(RaceFinishJobHandler.RaceFinishKind, race.Id, race.Schedule.EndsAt);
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
