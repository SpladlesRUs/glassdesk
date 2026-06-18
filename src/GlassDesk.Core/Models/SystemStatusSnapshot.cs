namespace GlassDesk.Core.Models;

public sealed class SystemStatusSnapshot
{
    public DateTimeOffset Now { get; init; } = DateTimeOffset.Now;
    public string DateTimeDisplay { get; init; } = string.Empty;
    public bool HasBattery { get; init; }
    public int BatteryPercent { get; init; }
    public bool IsCharging { get; init; }
    public bool IsNetworkConnected { get; init; }
    public string NetworkName { get; init; } = "Not connected";
    public bool IsWifi { get; init; }
    public int VolumePercent { get; init; }
    public bool IsMuted { get; init; }
    public int? BrightnessPercent { get; init; }
    public bool IsBluetoothEnabled { get; init; }
}
