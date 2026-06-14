import { useEffect, useMemo, useRef, useState } from 'react';
import {
  CartesianGrid,
  Line,
  LineChart,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts';
import { api, type Alert, type Device, type Reading } from './api';
import { buildConnection } from './signalr';

interface ChartPoint {
  time: string;
  value: number;
}

const STATUS_CLASS: Record<string, string> = {
  Online: 'badge ok',
  Offline: 'badge muted',
  Alarm: 'badge alarm',
};

const LEVEL_CLASS: Record<string, string> = {
  Info: 'badge muted',
  Warning: 'badge warn',
  Critical: 'badge alarm',
};

export default function App() {
  const [devices, setDevices] = useState<Record<string, Device>>({});
  const [alerts, setAlerts] = useState<Alert[]>([]);
  const [selected, setSelected] = useState<string | null>(null);
  const [history, setHistory] = useState<ChartPoint[]>([]);
  const [connected, setConnected] = useState(false);

  const selectedRef = useRef<string | null>(null);
  useEffect(() => {
    selectedRef.current = selected;
  }, [selected]);

  // Initial load + SignalR subscription.
  useEffect(() => {
    let mounted = true;

    void (async () => {
      const [deviceList, alertList] = await Promise.all([api.getDevices(), api.getAlerts()]);
      if (!mounted) return;
      setDevices(Object.fromEntries(deviceList.map((d) => [d.id, d])));
      setAlerts(alertList);
      const firstSensor = deviceList.find((d) => !d.controllable);
      if (firstSensor) setSelected(firstSensor.id);
    })();

    const connection = buildConnection();
    connection.on('DeviceUpdated', (device: Device) =>
      setDevices((prev) => ({ ...prev, [device.id]: device })),
    );
    connection.on('AlertRaised', (alert: Alert) =>
      setAlerts((prev) => [alert, ...prev].slice(0, 30)),
    );
    connection.on('ReadingReceived', (reading: Reading) => {
      if (reading.deviceId !== selectedRef.current) return;
      setHistory((prev) =>
        [...prev, { time: new Date(reading.timestampUtc).toLocaleTimeString(), value: reading.value }].slice(-60),
      );
    });
    connection.onreconnected(() => setConnected(true));
    connection.onclose(() => setConnected(false));
    connection
      .start()
      .then(() => mounted && setConnected(true))
      .catch(() => mounted && setConnected(false));

    return () => {
      mounted = false;
      void connection.stop();
    };
  }, []);

  // Load history whenever the selected device changes.
  useEffect(() => {
    if (!selected) return;
    void (async () => {
      const readings = await api.getHistory(selected);
      setHistory(readings.map((r) => ({ time: new Date(r.timestampUtc).toLocaleTimeString(), value: r.value })));
    })();
  }, [selected]);

  const deviceList = useMemo(() => Object.values(devices).sort((a, b) => a.room.localeCompare(b.room)), [devices]);
  const controllable = deviceList.filter((d) => d.controllable);
  const selectedDevice = selected ? devices[selected] : undefined;

  async function command(deviceId: string, action: string) {
    const updated = await api.sendCommand(deviceId, action);
    setDevices((prev) => ({ ...prev, [updated.id]: updated }));
  }

  return (
    <div className="layout">
      <header>
        <strong>🏢 Smart Building — Live Dashboard</strong>
        <span className={connected ? 'badge ok' : 'badge muted'}>{connected ? 'Live' : 'Connecting…'}</span>
      </header>

      <section className="card">
        <h2>Room control panel</h2>
        <div className="controls">
          {controllable.length === 0 && <span className="muted">No controllable devices.</span>}
          {controllable.map((d) => (
            <div key={d.id} className="control">
              <div>
                <div className="control-name">{d.name}</div>
                <div className="muted small">{d.room}</div>
              </div>
              <div className="control-actions">
                <span className={d.isOn ? 'badge ok' : 'badge muted'}>{d.isOn ? 'ON' : 'OFF'}</span>
                <button onClick={() => command(d.id, 'toggle')}>Toggle</button>
              </div>
            </div>
          ))}
        </div>
      </section>

      <section className="card">
        <h2>Devices</h2>
        <div className="tiles">
          {deviceList.map((d) => (
            <button
              key={d.id}
              className={`tile ${selected === d.id ? 'tile-active' : ''}`}
              onClick={() => !d.controllable && setSelected(d.id)}
            >
              <div className="tile-top">
                <span className="tile-name">{d.name}</span>
                <span className={STATUS_CLASS[d.status] ?? 'badge muted'}>{d.status}</span>
              </div>
              <div className="tile-value">
                {d.lastValue ?? '—'} <span className="unit">{d.unit}</span>
              </div>
              <div className="muted small">{d.room} · {d.type}</div>
            </button>
          ))}
        </div>
      </section>

      <div className="row">
        <section className="card grow">
          <h2>History {selectedDevice ? `· ${selectedDevice.name}` : ''}</h2>
          {history.length === 0 ? (
            <p className="muted">Select a sensor tile to see its live trend.</p>
          ) : (
            <ResponsiveContainer width="100%" height={260}>
              <LineChart data={history} margin={{ left: 4, right: 12, top: 8 }}>
                <CartesianGrid strokeDasharray="3 3" stroke="#243049" />
                <XAxis dataKey="time" tick={{ fontSize: 11 }} minTickGap={40} />
                <YAxis tick={{ fontSize: 11 }} width={40} />
                <Tooltip />
                <Line type="monotone" dataKey="value" stroke="#38bdf8" strokeWidth={2} dot={false} isAnimationActive={false} />
              </LineChart>
            </ResponsiveContainer>
          )}
        </section>

        <section className="card alerts">
          <h2>Alerts</h2>
          {alerts.length === 0 ? (
            <p className="muted">No alerts yet.</p>
          ) : (
            <ul>
              {alerts.map((a) => (
                <li key={a.id}>
                  <span className={LEVEL_CLASS[a.level] ?? 'badge muted'}>{a.level}</span>
                  <span className="alert-msg">{a.message}</span>
                  <span className="muted small">{a.room} · {new Date(a.timestampUtc).toLocaleTimeString()}</span>
                </li>
              ))}
            </ul>
          )}
        </section>
      </div>
    </div>
  );
}
