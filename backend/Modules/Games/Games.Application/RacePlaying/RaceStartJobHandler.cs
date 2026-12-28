using Games.Application.HuntRaces;
using Games.Application.TeamRuns;
using Games.Application.TreasureHunts;
using Games.Domain.TeamRuns;
using Shared.Domain.Exceptions;
using Shared.Jobs.Contracts;

namespace Games.Application.RacePlaying;

public sealed class RaceStartJobHandler : IJobHandler
{
    public const string RaceStartKind = "games.race-start";

    private readonly IHuntRaceRepository _raceRepository;
    private readonly ITreasureHuntRepository _huntRepository;
    private readonly ITeamRunRepository _runRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RaceStartJobHandler(
        IHuntRaceRepository raceRepository,
        ITreasureHuntRepository huntRepository,
        ITeamRunRepository runRepository,
        IUnitOfWork unitOfWork)
    {
        _raceRepository = raceRepository;
        _huntRepository = huntRepository;
        _runRepository = runRepository;
        _unitOfWork = unitOfWork;
    }

    public string Kind => RaceStartKind;

    // The subject is the race. A late or repeated run is safe, because RaceStarter starts only a scheduled race
    // whose start has come; the race and its teams' runs are saved together.
    public async Task ExecuteAsync(Guid subjectId)
    {
        var race = await _raceRepository.GetByIdAsync(subjectId);
        if (race is null)
        {
            throw new NotFoundException("The race no longer exists.");
        }
        var hunt = await _huntRepository.GetByIdAsync(race.HuntId);
        if (hunt is null)
        {
            throw new NotFoundException("The treasure hunt no longer exists.");
        }

        var runs = RaceStarter.Start(race, hunt, DateTime.UtcNow);
        foreach (var run in runs)
        {
            _runRepository.Add(run);
        }
        await _unitOfWork.SaveChangesAsync();
    }
}
