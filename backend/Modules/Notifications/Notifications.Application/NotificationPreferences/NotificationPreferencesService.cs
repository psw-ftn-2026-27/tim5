namespace Notifications.Application.NotificationPreferences;

public sealed class NotificationPreferencesService
{
    private readonly INotificationPreferencesRepository _preferencesRepository;
    private readonly IUnitOfWork _unitOfWork;

    public NotificationPreferencesService(INotificationPreferencesRepository preferencesRepository, IUnitOfWork unitOfWork)
    {
        _preferencesRepository = preferencesRepository;
        _unitOfWork = unitOfWork;
    }

    // Preferences are loaded by the caller's own ID, so a user only ever changes their own.
    public async Task SaveAsync(Guid userId, NotificationPreferencesInputDto dto)
    {
        var preferences = await _preferencesRepository.GetByUserAsync(userId);
        if (preferences is null)
        {
            _preferencesRepository.Add(new Domain.NotificationPreferences.NotificationPreferences(userId, dto.DisabledTypes));
        }
        else
        {
            preferences.ChangeDisabledTypes(dto.DisabledTypes);
        }
        await _unitOfWork.SaveChangesAsync();
    }
}
