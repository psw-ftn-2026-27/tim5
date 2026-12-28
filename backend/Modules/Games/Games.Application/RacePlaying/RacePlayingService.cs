using Exploration.Contracts;
using Games.Application.HuntRaces;
using Games.Application.TeamRuns;
using Games.Application.TreasureHunts;
using Games.Domain.HuntRaces;
using Games.Domain.Quizzes;
using Games.Domain.TeamRuns;
using Games.Domain.TreasureHunts;
using Shared.Domain.Exceptions;

namespace Games.Application.RacePlaying;

public sealed class RacePlayingService
{
    private const int MaxExtraMeters = 100;

    private readonly ITeamRunRepository _runRepository;
    private readonly IHuntRaceRepository _raceRepository;
    private readonly ITreasureHuntRepository _huntRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly IUnitOfWork _unitOfWork;

    public RacePlayingService(
        ITeamRunRepository runRepository,
        IHuntRaceRepository raceRepository,
        ITreasureHuntRepository huntRepository,
        IExplorationApi explorationApi,
        IUnitOfWork unitOfWork)
    {
        _runRepository = runRepository;
        _raceRepository = raceRepository;
        _huntRepository = huntRepository;
        _explorationApi = explorationApi;
        _unitOfWork = unitOfWork;
    }

    // A solved quiz changes the run of the member's whole team.
    public async Task<QuizResultDto> SubmitRaceQuizAsync(Guid userId, Guid raceId, QuizSubmissionDto submission)
    {
        var position = await GetPositionAsync(userId, "Set your position in the position simulator before submitting the quiz's answers.");
        var race = await GetRaceAsync(raceId);
        var hunt = await GetHuntAsync(race.HuntId);
        var run = await GetRunAsync(raceId, userId);

        var extraMeters = Random.Shared.NextDouble() * MaxExtraMeters;
        var result = RaceQuizSolver.Submit(hunt, race, run, userId, position, submission.SelectedAnswers, extraMeters, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
        return new QuizResultDto(result.CorrectCount, result.QuestionCount, result.IsSolved);
    }

    // The rest of the outcome is read from the race's play view.
    public async Task CheckRaceLocationAsync(Guid userId, Guid raceId)
    {
        var position = await GetPositionAsync(userId, "Set your position in the position simulator before checking your location.");
        var race = await GetRaceAsync(raceId);
        var hunt = await GetHuntAsync(race.HuntId);
        var run = await GetRunAsync(raceId, userId);

        var extraMeters = Random.Shared.NextDouble() * MaxExtraMeters;
        RaceLocationChecker.Check(hunt, race, run, userId, position, extraMeters, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Location> GetPositionAsync(Guid userId, string missingMessage)
    {
        var position = await _explorationApi.GetCurrentPositionAsync(userId);
        if (position is null)
        {
            throw new NotFoundException(missingMessage);
        }

        return new Location(position.Latitude, position.Longitude);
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

    private async Task<TreasureHunt> GetHuntAsync(Guid huntId)
    {
        var hunt = await _huntRepository.GetByIdAsync(huntId);
        if (hunt is null)
        {
            throw new NotFoundException("The treasure hunt no longer exists.");
        }

        return hunt;
    }

    private async Task<TeamRun> GetRunAsync(Guid raceId, Guid userId)
    {
        var run = await _runRepository.GetByRaceAndMemberAsync(raceId, userId);
        if (run is null)
        {
            throw new NotFoundException("Your team does not take part in this race.");
        }

        return run;
    }
}
