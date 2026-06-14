using SmartBuilding.Domain.Entities;

namespace SmartBuilding.Domain.Interfaces;

/// <summary>
/// Port for pushing live updates to connected clients. Implemented in the API layer
/// with SignalR (the hub lives there), keeping the dependency arrow pointing inward.
/// </summary>
public interface IRealtimeNotifier
{
    Task ReadingReceivedAsync(SensorReading reading);
    Task AlertRaisedAsync(Alert alert);
    Task DeviceUpdatedAsync(Device device);
}
