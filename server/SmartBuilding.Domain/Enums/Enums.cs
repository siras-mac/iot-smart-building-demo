namespace SmartBuilding.Domain.Enums;

public enum SensorType
{
    Temperature = 1,
    Humidity = 2,
    CO2 = 3,
    Occupancy = 4,
    Power = 5
}

public enum DeviceStatus
{
    Online = 1,
    Offline = 2,
    Alarm = 3
}

public enum AlertLevel
{
    Info = 1,
    Warning = 2,
    Critical = 3
}
