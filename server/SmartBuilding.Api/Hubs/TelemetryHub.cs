using Microsoft.AspNetCore.SignalR;

namespace SmartBuilding.Api.Hubs;

/// <summary>
/// Broadcast-only hub. Clients connect to receive ReadingReceived / AlertRaised /
/// DeviceUpdated events; commands are sent over REST.
/// </summary>
public class TelemetryHub : Hub
{
}
