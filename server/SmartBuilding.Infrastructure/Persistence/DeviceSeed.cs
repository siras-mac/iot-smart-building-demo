using MongoDB.Driver;
using SmartBuilding.Domain.Entities;
using SmartBuilding.Domain.Enums;

namespace SmartBuilding.Infrastructure.Persistence;

/// <summary>
/// Seeds the device catalogue. The simulator publishes telemetry for the sensor devices;
/// the AC unit is controllable from the dashboard's room panel.
/// </summary>
public static class DeviceSeed
{
    public static async Task SeedAsync(MongoContext context, CancellationToken cancellationToken = default)
    {
        var collection = context.Database.GetCollection<Device>("devices");
        if (await collection.CountDocumentsAsync(FilterDefinition<Device>.Empty, cancellationToken: cancellationToken) > 0)
            return;

        var devices = new List<Device>
        {
            new() { Id = "dev-101-temp", Name = "Temp Sensor 101", Room = "Room 101", Type = SensorType.Temperature, Unit = "°C" },
            new() { Id = "dev-101-co2", Name = "CO₂ Sensor 101", Room = "Room 101", Type = SensorType.CO2, Unit = "ppm" },
            new() { Id = "dev-101-ac", Name = "Air Conditioner 101", Room = "Room 101", Type = SensorType.Temperature, Controllable = true, IsOn = true, Status = DeviceStatus.Online },
            new() { Id = "dev-102-temp", Name = "Temp Sensor 102", Room = "Room 102", Type = SensorType.Temperature, Unit = "°C" },
            new() { Id = "dev-102-humidity", Name = "Humidity Sensor 102", Room = "Room 102", Type = SensorType.Humidity, Unit = "%" },
            new() { Id = "dev-lobby-power", Name = "Power Meter Lobby", Room = "Lobby", Type = SensorType.Power, Unit = "%" },
            new() { Id = "dev-lobby-occupancy", Name = "Occupancy Lobby", Room = "Lobby", Type = SensorType.Occupancy, Unit = "people" },
        };

        await collection.InsertManyAsync(devices, cancellationToken: cancellationToken);
    }
}
