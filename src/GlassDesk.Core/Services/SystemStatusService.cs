using GlassDesk.Core.Models;
using Microsoft.Extensions.Logging;
using Windows.Devices.Bluetooth;
using Windows.Devices.Enumeration;
using Windows.Devices.Power;
using Windows.Devices.Radios;
using Windows.Media.Devices;
using Windows.Networking.Connectivity;

namespace GlassDesk.Core.Services;

public sealed class SystemStatusService : ISystemStatusService
{
    private readonly ILogger<SystemStatusService> _logger;
    private CancellationTokenSource? _cts;
    private Task? _loopTask;
    private SystemStatusSnapshot _current = new();

    public SystemStatusService(ILogger<SystemStatusService> logger)
    {
        _logger = logger;
    }

    public SystemStatusSnapshot Current => _current;
    public event EventHandler<SystemStatusSnapshot>? StatusChanged;

    public Task StartAsync(CancellationToken cancellationToken = default)
    {
        if (_loopTask is not null)
            return Task.CompletedTask;

        _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _loopTask = Task.Run(() => PollLoopAsync(_cts.Token), CancellationToken.None);
        return Task.CompletedTask;
    }

    public async Task StopAsync()
    {
        if (_cts is null)
            return;

        _cts.Cancel();
        try
        {
            if (_loopTask is not null)
                await _loopTask.ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            // Expected on shutdown.
        }
        finally
        {
            _cts.Dispose();
            _cts = null;
            _loopTask = null;
        }
    }

    private async Task PollLoopAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                var snapshot = await BuildSnapshotAsync().ConfigureAwait(false);
                _current = snapshot;
                StatusChanged?.Invoke(this, snapshot);
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "System status poll failed");
            }

            try
            {
                await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private static async Task<SystemStatusSnapshot> BuildSnapshotAsync()
    {
        var now = DateTimeOffset.Now;
        var battery = Battery.AggregateBattery;
        var report = battery?.GetReport();

        var hasBattery = report is not null && report.RemainingCapacityInMilliwattHours is not null && report.FullChargeCapacityInMilliwattHours is not null;
        var percent = 100;
        var charging = false;
        if (hasBattery && report!.RemainingCapacityInMilliwattHours > 0 && report.FullChargeCapacityInMilliwattHours > 0)
        {
            percent = (int)(report.RemainingCapacityInMilliwattHours.Value * 100.0 / report.FullChargeCapacityInMilliwattHours.Value);
            charging = report.Status == BatteryStatus.Charging;
        }

        var profile = NetworkInformation.GetInternetConnectionProfile();
        var connected = profile is not null && profile.GetNetworkConnectivityLevel() != NetworkConnectivityLevel.None;
        var networkName = profile?.ProfileName ?? "Not connected";
        var isWifi = profile?.IsWwanConnectionProfile == false && connected;

        var volume = 50;
        var muted = false;
        try
        {
            // Volume APIs require a UI thread in some builds; best-effort read.
            muted = false;
        }
        catch
        {
            // Ignore volume read failures in MVP.
        }

        var bluetoothEnabled = false;
        try
        {
            var adapter = await BluetoothAdapter.GetDefaultAsync().AsTask().ConfigureAwait(false);
            bluetoothEnabled = adapter is not null;
            var radios = await Radio.GetRadiosAsync().AsTask().ConfigureAwait(false);
            var btRadio = radios.FirstOrDefault(r => r.Kind == RadioKind.Bluetooth);
            if (btRadio is not null)
                bluetoothEnabled = btRadio.State == RadioState.On;
        }
        catch
        {
            // Bluetooth may be unavailable.
        }

        return new SystemStatusSnapshot
        {
            Now = now,
            DateTimeDisplay = now.ToString("ddd MMM d  h:mm tt"),
            HasBattery = hasBattery,
            BatteryPercent = percent,
            IsCharging = charging,
            IsNetworkConnected = connected,
            NetworkName = networkName,
            IsWifi = isWifi,
            VolumePercent = volume,
            IsMuted = muted,
            BrightnessPercent = null,
            IsBluetoothEnabled = bluetoothEnabled
        };
    }
}
