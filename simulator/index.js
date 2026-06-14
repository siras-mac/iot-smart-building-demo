import mqtt from 'mqtt';

// Mock MQTT publisher. Emits realistic-ish telemetry for the seeded sensor devices,
// with occasional spikes so the API's alert thresholds actually fire.
const url = process.env.MQTT_URL ?? 'mqtt://localhost:1883';
const topic = process.env.MQTT_TOPIC ?? 'smartbuilding/telemetry';
const intervalMs = Number(process.env.INTERVAL_MS ?? 2000);

const devices = [
  { deviceId: 'dev-101-temp', room: 'Room 101', sensorType: 'Temperature', unit: '°C', base: 24, spread: 4 },
  { deviceId: 'dev-101-co2', room: 'Room 101', sensorType: 'CO2', unit: 'ppm', base: 650, spread: 450 },
  { deviceId: 'dev-102-temp', room: 'Room 102', sensorType: 'Temperature', unit: '°C', base: 23, spread: 3 },
  { deviceId: 'dev-102-humidity', room: 'Room 102', sensorType: 'Humidity', unit: '%', base: 55, spread: 18 },
  { deviceId: 'dev-lobby-power', room: 'Lobby', sensorType: 'Power', unit: '%', base: 60, spread: 30 },
  { deviceId: 'dev-lobby-occupancy', room: 'Lobby', sensorType: 'Occupancy', unit: 'people', base: 8, spread: 6 },
];

function nextValue(device) {
  let value = device.base + (Math.random() * 2 - 1) * device.spread;
  if (Math.random() < 0.1) value += device.spread; // occasional spike to trigger alerts
  return Math.max(0, Math.round(value * 10) / 10);
}

const client = mqtt.connect(url, { reconnectPeriod: 3000 });

client.on('connect', () => {
  console.log(`[simulator] connected to ${url}; publishing to "${topic}" every ${intervalMs}ms`);
});
client.on('error', (err) => console.error('[simulator] MQTT error:', err.message));

setInterval(() => {
  if (!client.connected) return;
  for (const device of devices) {
    const payload = JSON.stringify({
      deviceId: device.deviceId,
      room: device.room,
      sensorType: device.sensorType,
      value: nextValue(device),
      unit: device.unit,
    });
    client.publish(topic, payload);
  }
}, intervalMs);
