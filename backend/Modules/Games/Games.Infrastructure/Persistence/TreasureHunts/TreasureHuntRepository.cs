using Games.Application.TreasureHunts;
using Games.Domain.TreasureHunts;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.TreasureHunts;

internal sealed class TreasureHuntRepository : ITreasureHuntRepository
{
    private readonly GamesDbContext _dbContext;

    public TreasureHuntRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<TreasureHunt?> GetByIdAsync(Guid id)
    {
        return _dbContext.TreasureHunts.FirstOrDefaultAsync(hunt => hunt.Id == id);
    }

    public void Add(TreasureHunt hunt)
    {
        _dbContext.TreasureHunts.Add(hunt);
    }

    public void Remove(TreasureHunt hunt)
    {
        _dbContext.TreasureHunts.Remove(hunt);
    }
}
