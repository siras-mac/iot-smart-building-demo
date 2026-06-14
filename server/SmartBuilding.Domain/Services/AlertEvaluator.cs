using SmartBuilding.Domain.Enums;

namespace SmartBuilding.Domain.Services;

/// <summary>
/// Pure threshold logic — decides whether a reading should raise an alert and at what level.
/// Kept in the domain so the rules are testable without any infrastructure.
/// </summary>
public static class AlertEvaluator
{
    public static (AlertLevel Level, string Message)? Evaluate(SensorType type, double value)
    {
        return type switch
        {
            SensorType.Temperature when value >= 35 => (AlertLevel.Critical, $"Temperature critical: {value:0.0}°C"),
            SensorType.Temperature when value >= 30 => (AlertLevel.Warning, $"Temperature high: {value:0.0}°C"),
            SensorType.CO2 when value >= 1500 => (AlertLevel.Critical, $"CO₂ critical: {value:0} ppm"),
            SensorType.CO2 when value >= 1000 => (AlertLevel.Warning, $"CO₂ elevated: {value:0} ppm"),
            SensorType.Humidity when value >= 70 => (AlertLevel.Warning, $"Humidity high: {value:0}%"),
            SensorType.Power when value >= 90 => (AlertLevel.Warning, $"Power load high: {value:0}%"),
            _ => null
        };
    }
}
