using SmartBuilding.Domain.Enums;

namespace SmartBuilding.Domain.Entities;

/// <summary>A single time-stamped measurement from a device.</summary>
public class SensorReading
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string DeviceId { get; set; } = string.Empty;
    public string Room { get; set; } = string.Empty;
    public SensorType Type { get; set; }
    public double Value { get; set; }
    public string Unit { get; set; } = string.Empty;
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
}
