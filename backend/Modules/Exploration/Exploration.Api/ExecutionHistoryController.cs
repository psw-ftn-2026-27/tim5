using Exploration.Application.ExecutionHistory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Shared.Domain;

namespace Exploration.Api;

[ApiController]
[Route("api/exploration/executions")]
[Authorize(Roles = "explorer")]
public sealed class ExecutionHistoryController : ControllerBase
{
    private readonly ExecutionHistoryQueries _historyQueries;

    public ExecutionHistoryController(ExecutionHistoryQueries historyQueries)
    {
        _historyQueries = historyQueries;
    }

    [HttpGet]
    public async Task<ActionResult<PageResult<ExecutionHistoryItemDto>>> GetHistory(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        return await _historyQueries.GetHistoryAsync(User.GetUserId(), page, pageSize);
    }

    [HttpGet("statistics")]
    public async Task<ActionResult<ExplorationStatisticsDto>> GetExplorationStatistics()
    {
        return await _historyQueries.GetExplorationStatisticsAsync(User.GetUserId());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ExecutionDetailsDto>> GetExecution(Guid id)
    {
        return await _historyQueries.GetExecutionAsync(User.GetUserId(), id);
    }
}
