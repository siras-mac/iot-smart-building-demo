using SmartBuilding.Domain.Entities;
using SmartBuilding.Domain.Interfaces;

namespace SmartBuilding.Application.Queries;

/// <summary>Read-side queries for history and alerts (used by the dashboard charts/lists).</summary>
public class QueryService
{
    private readonly IReadingRepository _readings;
    private readonly IAlertRepository _alerts;

    public QueryService(IReadingRepository readings, IAlertRepository alerts)
    {
        _readings = readings;
        _alerts = alerts;
    }

    public Task<IReadOnlyList<SensorReading>> GetHistoryAsync(string deviceId, int limit, CancellationToken cancellationToken = default)
        => _readings.GetHistoryAsync(deviceId, limit <= 0 || limit > 500 ? 100 : limit, cancellationToken);

    public Task<IReadOnlyList<Alert>> GetRecentAlertsAsync(int limit, CancellationToken cancellationToken = default)
        => _alerts.RecentAsync(limit <= 0 || limit > 200 ? 50 : limit, cancellationToken);
}
