using Games.Application.PlayerProgresses;
using Games.Domain.PlayerProgresses;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.PlayerProgresses;

internal sealed class PlayerProgressRepository : IPlayerProgressRepository
{
    private readonly GamesDbContext _dbContext;

    public PlayerProgressRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<PlayerProgress?> GetByUserAsync(Guid userId)
    {
        return _dbContext.PlayerProgresses.FirstOrDefaultAsync(progress => progress.UserId == userId);
    }

    public Task<PlayerProgress?> GetByGoalAsync(Guid goalId)
    {
        return _dbContext.PlayerProgresses.FirstOrDefaultAsync(progress => progress.Goals.Any(goal => goal.Id == goalId));
    }

    public Task<List<PlayerProgress>> GetByUsersAsync(List<Guid> userIds)
    {
        return _dbContext.PlayerProgresses
            .Where(progress => userIds.Contains(progress.UserId))
            .ToListAsync();
    }

    public void Add(PlayerProgress progress)
    {
        _dbContext.PlayerProgresses.Add(progress);
    }
}
