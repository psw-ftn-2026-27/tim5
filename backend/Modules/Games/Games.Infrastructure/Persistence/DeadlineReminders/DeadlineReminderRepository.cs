using Games.Application.DeadlineReminders;
using Games.Domain.DeadlineReminders;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.DeadlineReminders;

internal sealed class DeadlineReminderRepository : IDeadlineReminderRepository
{
    private readonly GamesDbContext _dbContext;

    public DeadlineReminderRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<DeadlineReminder?> GetByDeadlineAsync(Guid userId, DeadlineKind deadlineKind, Guid deadlineId)
    {
        return _dbContext.DeadlineReminders.FirstOrDefaultAsync(reminder =>
            reminder.UserId == userId && reminder.DeadlineKind == deadlineKind && reminder.DeadlineId == deadlineId);
    }

    public Task<DeadlineReminder?> GetByScheduleAsync(Guid scheduleId)
    {
        return _dbContext.DeadlineReminders.FirstOrDefaultAsync(reminder => reminder.ScheduleId == scheduleId);
    }

    public void Add(DeadlineReminder reminder)
    {
        _dbContext.DeadlineReminders.Add(reminder);
    }
}
