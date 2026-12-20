using Notifications.Domain.Notifications;
using Shared.Domain;

namespace Notifications.Domain.NotificationPreferences;

// Only the disabled types are stored, so a user without preferences has every type enabled.
public sealed class NotificationPreferences : AggregateRoot
{
    private readonly List<NotificationType> _disabledTypes = [];

    public Guid UserId { get; private set; }
    public IReadOnlyList<NotificationType> DisabledTypes => _disabledTypes;

    private NotificationPreferences() { }

    public NotificationPreferences(Guid userId, IEnumerable<NotificationType> disabledTypes)
        : base(Guid.NewGuid())
    {
        UserId = userId;
        ChangeDisabledTypes(disabledTypes);
    }

    public void ChangeDisabledTypes(IEnumerable<NotificationType> types)
    {
        _disabledTypes.Clear();
        _disabledTypes.AddRange(types.Distinct());
    }

    public bool IsEnabled(NotificationType type)
    {
        return !_disabledTypes.Contains(type);
    }
}
