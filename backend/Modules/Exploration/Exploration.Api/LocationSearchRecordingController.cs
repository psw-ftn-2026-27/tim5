using Exploration.Application.LocationSearchRecording;
using Exploration.Application.TourBrowsing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Exploration.Api;

[ApiController]
[Route("api/exploration/location-searches")]
[Authorize(Roles = "explorer")]
public sealed class LocationSearchRecordingController : ControllerBase
{
    private readonly LocationSearchRecordingService _recordingService;

    public LocationSearchRecordingController(LocationSearchRecordingService recordingService)
    {
        _recordingService = recordingService;
    }

    [HttpPost]
    public async Task<ActionResult> Record(TourSearchCriteriaDto criteria)
    {
        await _recordingService.RecordAsync(User.GetUserId(), criteria);
        return NoContent();
    }
}
