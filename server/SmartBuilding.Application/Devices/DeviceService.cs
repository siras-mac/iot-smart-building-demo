using SmartBuilding.Domain.Entities;
using SmartBuilding.Domain.Interfaces;

namespace SmartBuilding.Application.Devices;

/// <summary>A control command sent to a device from the room panel.</summary>
public record DeviceCommand(string Action);

public class DeviceService
{
    private readonly IDeviceRepository _devices;
    private readonly IRealtimeNotifier _notifier;

    public DeviceService(IDeviceRepository devices, IRealtimeNotifier notifier)
    {
        _devices = devices;
        _notifier = notifier;
    }

    public Task<IReadOnlyList<Device>> ListAsync(CancellationToken cancellationToken = default)
        => _devices.ListAsync(cancellationToken);

    /// <summary>Apply an on/off/toggle command to a controllable device.</summary>
    public async Task<Device> SendCommandAsync(string deviceId, DeviceCommand command, CancellationToken cancellationToken = default)
    {
        var device = await _devices.GetAsync(deviceId, cancellationToken)
            ?? throw new KeyNotFoundException($"Device '{deviceId}' was not found.");

        if (!device.Controllable)
            throw new InvalidOperationException($"Device '{deviceId}' is not controllable.");

        device.IsOn = command.Action.ToLowerInvariant() switch
        {
            "on" => true,
            "off" => false,
            "toggle" => !device.IsOn,
            _ => throw new InvalidOperationException($"Unknown action '{command.Action}'. Use on, off or toggle.")
        };
        device.LastSeenUtc = DateTime.UtcNow;

        await _devices.UpsertAsync(device, cancellationToken);
        await _notifier.DeviceUpdatedAsync(device);
        return device;
    }
}
