using Games.Application.ProgressViewing;
using Shared.Domain;

namespace Games.Application.PlayerProgresses;

public interface IPlayerProgressReadRepository
{
    Task<PageResult<XpGainDto>> GetXpHistoryAsync(Guid userId, int page, int pageSize);
}
