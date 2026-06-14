using Microsoft.AspNetCore.Mvc;
using SmartBuilding.Application.Queries;
using SmartBuilding.Domain.Entities;

namespace SmartBuilding.Api.Controllers;

[ApiController]
[Route("api/readings")]
public class ReadingsController : ControllerBase
{
    private readonly QueryService _queries;

    public ReadingsController(QueryService queries) => _queries = queries;

    /// <summary>Historical readings for a device (ascending), for charting.</summary>
    [HttpGet("{deviceId}/history")]
    public async Task<ActionResult<IReadOnlyList<SensorReading>>> History(string deviceId, [FromQuery] int limit = 100)
        => Ok(await _queries.GetHistoryAsync(deviceId, limit));
}
