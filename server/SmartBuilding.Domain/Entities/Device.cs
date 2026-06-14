using SmartBuilding.Domain.Enums;

namespace SmartBuilding.Domain.Entities;

/// <summary>A sensor or actuator in the building. Id is the stable device identifier.</summary>
public class Device
{
    public string Id { get; set; } = string.Empty; // e.g. "dev-temp-101"
    public string Name { get; set; } = string.Empty;
    public string Room { get; set; } = string.Empty;
    public SensorType Type { get; set; }
    public DeviceStatus Status { get; set; } = DeviceStatus.Offline;
    public double? LastValue { get; set; }
    public string Unit { get; set; } = string.Empty;
    public DateTime? LastSeenUtc { get; set; }

    /// <summary>Whether this device can be controlled from the room panel (e.g. an AC unit).</summary>
    public bool Controllable { get; set; }
    public bool IsOn { get; set; }
}
