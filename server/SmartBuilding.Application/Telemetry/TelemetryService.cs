using SmartBuilding.Domain.Entities;
using SmartBuilding.Domain.Enums;
using SmartBuilding.Domain.Interfaces;
using SmartBuilding.Domain.Services;

namespace SmartBuilding.Application.Telemetry;

/// <summary>Inbound telemetry payload (after the MQTT message has been parsed).</summary>
public record TelemetryInput(string DeviceId, string Room, SensorType Type, double Value, string Unit);

/// <summary>
/// Core ingestion use-case: persist the reading, update the device snapshot, evaluate
/// alert thresholds, and push everything to connected clients in real time.
/// </summary>
public class TelemetryService
{
    private readonly IReadingRepository _readings;
    private readonly IDeviceRepository _devices;
    private readonly IAlertRepository _alerts;
    private readonly IRealtimeNotifier _notifier;

    public TelemetryService(
        IReadingRepository readings,
        IDeviceRepository devices,
        IAlertRepository alerts,
        IRealtimeNotifier notifier)
    {
        _readings = readings;
        _devices = devices;
        _alerts = alerts;
        _notifier = notifier;
    }

    public async Task IngestAsync(TelemetryInput input, CancellationToken cancellationToken = default)
    {
        var reading = new SensorReading
        {
            DeviceId = input.DeviceId,
            Room = input.Room,
            Type = input.Type,
            Value = input.Value,
            Unit = input.Unit,
            TimestampUtc = DateTime.UtcNow
        };
        await _readings.AddAsync(reading, cancellationToken);

        var device = await _devices.GetAsync(input.DeviceId, cancellationToken)
            ?? new Device { Id = input.DeviceId, Name = input.DeviceId, Type = input.Type };

        device.Room = input.Room;
        device.Type = input.Type;
        device.LastValue = input.Value;
        device.Unit = input.Unit;
        device.LastSeenUtc = DateTime.UtcNow;
        device.Status = DeviceStatus.Online;

        var evaluation = AlertEvaluator.Evaluate(input.Type, input.Value);
        if (evaluation is { } breach)
        {
            device.Status = DeviceStatus.Alarm;
            var alert = new Alert
            {
                DeviceId = input.DeviceId,
                Room = input.Room,
                Level = breach.Level,
                Message = breach.Message,
                Value = input.Value
            };
            await _alerts.AddAsync(alert, cancellationToken);
            await _notifier.AlertRaisedAsync(alert);
        }

        await _devices.UpsertAsync(device, cancellationToken);
        await _notifier.ReadingReceivedAsync(reading);
        await _notifier.DeviceUpdatedAsync(device);
    }
}
