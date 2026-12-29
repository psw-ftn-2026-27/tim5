using Games.Application.TreasureHuntAttempts;
using Games.Domain.TreasureHuntAttempts;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.TreasureHuntAttempts;

internal sealed class TreasureHuntAttemptRepository : ITreasureHuntAttemptRepository
{
    private readonly GamesDbContext _dbContext;

    public TreasureHuntAttemptRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<TreasureHuntAttempt?> GetByIdAsync(Guid id)
    {
        return _dbContext.TreasureHuntAttempts.FirstOrDefaultAsync(attempt => attempt.Id == id);
    }

    public Task<TreasureHuntAttempt?> GetByIdAndUserAsync(Guid id, Guid userId)
    {
        return _dbContext.TreasureHuntAttempts.FirstOrDefaultAsync(attempt => attempt.Id == id && attempt.UserId == userId);
    }

    public Task<List<TreasureHuntAttempt>> GetByHuntAndUserAsync(Guid huntId, Guid userId)
    {
        return _dbContext.TreasureHuntAttempts
            .Where(attempt => attempt.HuntId == huntId && attempt.UserId == userId)
            .ToListAsync();
    }

    public Task<TreasureHuntAttempt?> GetStartedAsync(Guid huntId, Guid userId)
    {
        return _dbContext.TreasureHuntAttempts
            .FirstOrDefaultAsync(attempt =>
                attempt.HuntId == huntId && attempt.UserId == userId && attempt.Status == AttemptStatus.Started);
    }

    public Task<List<TreasureHuntAttempt>> GetByHuntAsync(Guid huntId)
    {
        return _dbContext.TreasureHuntAttempts
            .Where(attempt => attempt.HuntId == huntId)
            .ToListAsync();
    }

    public Task<List<TreasureHuntAttempt>> GetCompletedByOtherPlayersAsync(Guid huntId, Guid userId)
    {
        return _dbContext.TreasureHuntAttempts
            .Where(attempt =>
                attempt.HuntId == huntId && attempt.UserId != userId && attempt.Status == AttemptStatus.Completed)
            .ToListAsync();
    }

    public void Add(TreasureHuntAttempt attempt)
    {
        _dbContext.TreasureHuntAttempts.Add(attempt);
    }
}
