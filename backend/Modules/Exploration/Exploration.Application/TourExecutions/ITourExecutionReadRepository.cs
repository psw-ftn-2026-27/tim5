using Exploration.Application.ExecutionHistory;
using Exploration.Application.TourExecution;
using Shared.Domain;

namespace Exploration.Application.TourExecutions;

public interface ITourExecutionReadRepository
{
    Task<ActiveTourExecutionDto?> GetActiveAsync(Guid touristId, DateTime now);
    Task<PageResult<ExecutionHistoryItemDto>> GetHistoryAsync(Guid touristId, int page, int pageSize, DateTime now);
    Task<List<StartedTourDto>> GetStartedAsync(IReadOnlyCollection<Guid> tourIds);
}
