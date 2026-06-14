# 🏢 Smart Building IoT — Demo

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![SignalR](https://img.shields.io/badge/SignalR-realtime-512BD4)
![React](https://img.shields.io/badge/React-18-61DAFB?logo=react&logoColor=black)
![MongoDB](https://img.shields.io/badge/MongoDB-7-47A248?logo=mongodb&logoColor=white)
![MQTT](https://img.shields.io/badge/MQTT-Mosquitto-660066?logo=eclipsemosquitto&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?logo=docker&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-green)

> **Demo / reference implementation** inspired by smart-building / smart-hotel IoT work
> (Bangkok University). **This is not company code** — sensor data is produced by a mock
> MQTT simulator and everything runs locally.

A real-time building monitoring slice: a **simulator** publishes sensor telemetry over **MQTT**,
a **.NET 8** service ingests it (Clean Architecture), stores history in **MongoDB**, evaluates
**alert thresholds**, and pushes live updates to a **React** dashboard over **SignalR** — which
also drives a **room control panel**.

---

## ✨ Features

- **End-to-end real-time pipeline** — MQTT → ingestion use-case → MongoDB → SignalR → React.
- **Live sensor dashboard** — device tiles update in real time; click a sensor to see its trend.
- **Alert engine** — pure domain thresholds (temperature, CO₂, humidity, power) raise live alerts.
- **Historical chart** — MongoDB-backed history, streamed forward as new readings arrive.
- **Room control panel** — toggle a controllable device (AC); the change broadcasts to all clients.
- **MQTT simulator** — Node publisher emitting realistic values with occasional spikes.
- **Clean Architecture** server — Domain / Application / Infrastructure / Api; SignalR implements a domain port.

## 🏛️ Architecture

```mermaid
flowchart LR
    SIM[MQTT Simulator] -->|publish| BROKER[(Mosquitto)]
    BROKER -->|subscribe| SUB[MQTT BackgroundService]
    SUB --> UC[TelemetryService use-case]
    UC --> MONGO[(MongoDB)]
    UC --> EVAL[AlertEvaluator]
    UC --> NOTI[IRealtimeNotifier]
    NOTI --> HUB[SignalR Hub]
    HUB -->|live events| UI[React Dashboard]
    UI -->|REST command| API[Devices controller] --> UC
```

**Layering (server):**

```
server/
├── SmartBuilding.Domain/         # entities, enums, AlertEvaluator, ports (incl. IRealtimeNotifier)
├── SmartBuilding.Application/    # TelemetryService, DeviceService, QueryService
├── SmartBuilding.Infrastructure/ # MongoDB repos, MQTT subscriber background service, seed
└── SmartBuilding.Api/            # SignalR hub + notifier, controllers, Program
```

## 🧱 Repository structure

```
iot-smart-building-demo/
├── server/                # .NET 8 API (Clean Architecture) + xUnit domain tests
├── simulator/             # Node MQTT publisher (mock sensors)
├── client/                # React + Vite + TS dashboard (SignalR + Recharts)
├── mosquitto/config/      # broker config
└── docker-compose.yml     # mongo + mosquitto + api + simulator + client
```

## 🚀 Run it locally

**Prerequisites:** Docker Desktop.

```bash
docker compose up --build
```

| Service        | URL                                  |
|----------------|--------------------------------------|
| Dashboard      | http://localhost:8086                |
| API + Swagger  | http://localhost:8087/swagger        |
| SignalR hub    | ws://localhost:8087/hubs/telemetry   |
| MongoDB        | localhost:27017                      |
| MQTT broker    | localhost:1883                       |

Within a few seconds of `up`, the simulator starts publishing, tiles begin updating live, the
history chart animates, and spikes raise alerts in the panel. Toggle the **Air Conditioner** in
the room control panel and watch the state broadcast instantly.

## ✨ How the realtime flow works

1. The **simulator** publishes JSON telemetry to `smartbuilding/telemetry` every 2s.
2. The API's **MQTT background service** parses each message and calls `TelemetryService.IngestAsync`.
3. The use-case stores the reading (Mongo), updates the device snapshot, runs `AlertEvaluator`,
   and calls `IRealtimeNotifier` (SignalR) to broadcast `ReadingReceived` / `AlertRaised` / `DeviceUpdated`.
4. The **React** client, subscribed via SignalR, updates tiles, the chart and the alerts list.

## 🧪 Tests

```bash
dotnet test server/SmartBuilding.sln    # requires the .NET 8 SDK locally
```

`AlertEvaluatorTests` cover the threshold rules (breaching → expected level; normal → no alert).

## 📝 Notes

- **All data is mock** — sensor values come from the simulator; no physical devices or external services.
- MongoDB stores readings in a standard collection ordered by timestamp (sufficient for the demo's
  time-series charting); a production system might use a MongoDB time-series collection.

## 📄 License

[MIT](./LICENSE) © 2026 Sira Sirapavarad
