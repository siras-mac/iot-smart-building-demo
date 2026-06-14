using Microsoft.AspNetCore.Mvc;
using SmartBuilding.Application.Queries;
using SmartBuilding.Domain.Entities;

namespace SmartBuilding.Api.Controllers;

[ApiController]
[Route("api/alerts")]
public class AlertsController : ControllerBase
{
    private readonly QueryService _queries;

    public AlertsController(QueryService queries) => _queries = queries;

    /// <summary>Most recent alerts.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Alert>>> Recent([FromQuery] int limit = 50)
        => Ok(await _queries.GetRecentAlertsAsync(limit));
}
