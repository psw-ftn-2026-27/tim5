using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Commissioning;

namespace Payment.Api;

[ApiController]
[Route("api/payment/commission")]
[Authorize(Roles = "administrator")]
public sealed class CommissioningController : ControllerBase
{
    private readonly CommissioningService _commissioningService;
    private readonly CommissioningQueries _commissioningQueries;

    public CommissioningController(CommissioningService commissioningService, CommissioningQueries commissioningQueries)
    {
        _commissioningService = commissioningService;
        _commissioningQueries = commissioningQueries;
    }

    [HttpGet]
    public async Task<ActionResult<CommissionDto>> GetCommission()
    {
        return await _commissioningQueries.GetCommissionAsync();
    }

    [HttpPut]
    public async Task<ActionResult> ChangeCommission(ChangeCommissionDto dto)
    {
        await _commissioningService.ChangeCommissionAsync(dto);
        return NoContent();
    }
}
