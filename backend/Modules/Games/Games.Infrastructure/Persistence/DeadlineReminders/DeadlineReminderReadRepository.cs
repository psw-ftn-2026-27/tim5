using Games.Application.DeadlineReminders;
using Games.Application.DeadlineTracking;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.DeadlineReminders;

internal sealed class DeadlineReminderReadRepository : IDeadlineReminderReadRepository
{
    private readonly GamesDbContext _dbContext;

    public DeadlineReminderReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // A removed reminder is not set, so it is left out.
    public Task<List<ReminderSettingDto>> GetSetRemindersAsync(Guid userId)
    {
        return _dbContext.DeadlineReminders
            .Where(reminder => reminder.UserId == userId && reminder.HoursBefore != null)
            .Select(reminder => new ReminderSettingDto(reminder.DeadlineKind, reminder.DeadlineId, reminder.HoursBefore!.Value))
            .ToListAsync();
    }
}
