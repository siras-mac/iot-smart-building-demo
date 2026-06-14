using SmartBuilding.Domain.Enums;

namespace SmartBuilding.Domain.Entities;

/// <summary>An alert raised when a reading breaches a threshold.</summary>
public class Alert
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string DeviceId { get; set; } = string.Empty;
    public string Room { get; set; } = string.Empty;
    public AlertLevel Level { get; set; }
    public string Message { get; set; } = string.Empty;
    public double Value { get; set; }
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
}
