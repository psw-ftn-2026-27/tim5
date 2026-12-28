using Games.Application.HuntRaces;
using Games.Application.PlayerProgresses;
using Games.Application.TeamRuns;
using Games.Application.TreasureHunts;
using Games.Domain.PlayerProgresses;
using Games.Domain.TeamRuns;
using Shared.Domain.Exceptions;
using Shared.Jobs.Contracts;

namespace Games.Application.RacePlaying;

public sealed class RaceFinishJobHandler : IJobHandler
{
    public const string RaceFinishKind = "games.race-finish";

    private readonly IHuntRaceRepository _raceRepository;
    private readonly ITreasureHuntRepository _huntRepository;
    private readonly ITeamRunRepository _runRepository;
    private readonly IPlayerProgressRepository _progressRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RaceFinishJobHandler(
        IHuntRaceRepository raceRepository,
        ITreasureHuntRepository huntRepository,
        ITeamRunRepository runRepository,
        IPlayerProgressRepository progressRepository,
        IUnitOfWork unitOfWork)
    {
        _raceRepository = raceRepository;
        _huntRepository = huntRepository;
        _runRepository = runRepository;
        _progressRepository = progressRepository;
        _unitOfWork = unitOfWork;
    }

    public string Kind => RaceFinishKind;

    // The subject is the race. A late or repeated run is safe, because RaceFinisher finishes only a running race
    // whose time is up. The race, the runs and the progresses are saved together.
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
        var runs = await _runRepository.GetByRaceAsync(race.Id);

        // A member gets a progress the first time they could earn XP, as in a solo attempt.
        var memberIds = runs.SelectMany(run => run.MemberIds).Distinct().ToList();
        var progresses = await _progressRepository.GetByUsersAsync(memberIds);
        foreach (var memberId in memberIds.Where(memberId => progresses.All(progress => progress.UserId != memberId)))
        {
            var progress = new PlayerProgress(memberId);
            _progressRepository.Add(progress);
            progresses.Add(progress);
        }

        RaceFinisher.Finish(race, hunt, runs, progresses, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }
}
