using FluentAssertions;
using SmartBuilding.Domain.Enums;
using SmartBuilding.Domain.Services;
using Xunit;

namespace SmartBuilding.Domain.Tests;

public class AlertEvaluatorTests
{
    [Theory]
    [InlineData(SensorType.Temperature, 36, AlertLevel.Critical)]
    [InlineData(SensorType.Temperature, 31, AlertLevel.Warning)]
    [InlineData(SensorType.CO2, 1600, AlertLevel.Critical)]
    [InlineData(SensorType.CO2, 1100, AlertLevel.Warning)]
    [InlineData(SensorType.Humidity, 75, AlertLevel.Warning)]
    public void Evaluate_BreachingValue_ReturnsExpectedLevel(SensorType type, double value, AlertLevel expected)
    {
        var result = AlertEvaluator.Evaluate(type, value);

        result.Should().NotBeNull();
        result!.Value.Level.Should().Be(expected);
    }

    [Theory]
    [InlineData(SensorType.Temperature, 24)]
    [InlineData(SensorType.CO2, 600)]
    [InlineData(SensorType.Occupancy, 10)]
    public void Evaluate_NormalValue_ReturnsNull(SensorType type, double value)
    {
        AlertEvaluator.Evaluate(type, value).Should().BeNull();
    }
}
