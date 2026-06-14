using Microsoft.AspNetCore.SignalR;
using SmartBuilding.Api.Hubs;
using SmartBuilding.Domain.Entities;
using SmartBuilding.Domain.Interfaces;

namespace SmartBuilding.Api.Realtime;

/// <summary>SignalR implementation of the domain's realtime port.</summary>
public class SignalRNotifier : IRealtimeNotifier
{
    private readonly IHubContext<TelemetryHub> _hub;

    public SignalRNotifier(IHubContext<TelemetryHub> hub) => _hub = hub;

    public Task ReadingReceivedAsync(SensorReading reading) => _hub.Clients.All.SendAsync("ReadingReceived", reading);

    public Task AlertRaisedAsync(Alert alert) => _hub.Clients.All.SendAsync("AlertRaised", alert);

    public Task DeviceUpdatedAsync(Device device) => _hub.Clients.All.SendAsync("DeviceUpdated", device);
}
