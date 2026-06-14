import { HubConnectionBuilder, LogLevel, type HubConnection } from '@microsoft/signalr';
import { api } from './api';

/** Builds (but does not start) the SignalR connection to the telemetry hub. */
export function buildConnection(): HubConnection {
  return new HubConnectionBuilder()
    .withUrl(`${api.baseUrl}/hubs/telemetry`)
    .withAutomaticReconnect()
    .configureLogging(LogLevel.Warning)
    .build();
}
