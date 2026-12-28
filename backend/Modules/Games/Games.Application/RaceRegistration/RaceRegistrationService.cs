using Games.Application.HuntRaces;
using Games.Application.TreasureHuntAttempts;
using Games.Domain.HuntRaces;
using Shared.Domain.Exceptions;

namespace Games.Application.RaceRegistration;

public sealed class RaceRegistrationService
{
    private readonly IHuntRaceRepository _raceRepository;
    private readonly ITreasureHuntAttemptRepository _attemptRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RaceRegistrationService(
        IHuntRaceRepository raceRepository,
        ITreasureHuntAttemptRepository attemptRepository,
        IUnitOfWork unitOfWork)
    {
        _raceRepository = raceRepository;
        _attemptRepository = attemptRepository;
        _unitOfWork = unitOfWork;
    }

    // The player's interrupted solo attempt is saved together with the team.
    public async Task RegisterTeamAsync(Guid userId, Guid raceId, TeamInputDto dto)
    {
        var race = await GetRaceAsync(raceId);
        var userAttempts = await _attemptRepository.GetByHuntAndUserAsync(race.HuntId, userId);

        RaceEntry.Register(race, userAttempts, userId, dto.Name, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<JoinedRaceDto> JoinTeamAsync(Guid userId, TeamCodeDto dto)
    {
        var race = await _raceRepository.GetByTeamCodeAsync(dto.Code);
        if (race is null)
        {
            throw new NotFoundException("No team has that code.");
        }
        var userAttempts = await _attemptRepository.GetByHuntAndUserAsync(race.HuntId, userId);

        RaceEntry.Join(race, userAttempts, userId, dto.Code, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
        return new JoinedRaceDto(race.Id);
    }

    public async Task LeaveTeamAsync(Guid userId, Guid raceId)
    {
        var race = await GetRaceAsync(raceId);

        race.LeaveTeam(userId);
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
