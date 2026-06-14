const API_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:8087';

export interface Device {
  id: string;
  name: string;
  room: string;
  type: string;
  status: string;
  lastValue: number | null;
  unit: string;
  lastSeenUtc: string | null;
  controllable: boolean;
  isOn: boolean;
}

export interface Reading {
  id: string;
  deviceId: string;
  room: string;
  type: string;
  value: number;
  unit: string;
  timestampUtc: string;
}

export interface Alert {
  id: string;
  deviceId: string;
  room: string;
  level: string;
  message: string;
  value: number;
  timestampUtc: string;
}

async function get<T>(path: string): Promise<T> {
  const res = await fetch(`${API_URL}${path}`);
  if (!res.ok) throw new Error(`Request failed (${res.status})`);
  return (await res.json()) as T;
}

export const api = {
  baseUrl: API_URL,
  getDevices: () => get<Device[]>('/api/devices'),
  getAlerts: () => get<Alert[]>('/api/alerts?limit=30'),
  getHistory: (deviceId: string) => get<Reading[]>(`/api/readings/${deviceId}/history?limit=60`),
  sendCommand: async (deviceId: string, action: string): Promise<Device> => {
    const res = await fetch(`${API_URL}/api/devices/${deviceId}/command`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ action }),
    });
    if (!res.ok) throw new Error('Command failed');
    return (await res.json()) as Device;
  },
};
