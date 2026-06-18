using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GlassDesk.Core.Models;
using GlassDesk.Core.Services;
using GlassDesk.Themes;

namespace GlassDesk.Shell.ViewModels;

public partial class TopBarViewModel : ObservableObject
{
    private readonly ISystemStatusService _systemStatusService;
    private readonly IConfigService _configService;
    private readonly IThemeService _themeService;

    [ObservableProperty]
    private string _dateTimeDisplay = string.Empty;

    [ObservableProperty]
    private string _networkName = string.Empty;

    [ObservableProperty]
    private string _batteryDisplay = string.Empty;

    [ObservableProperty]
    private string _volumeDisplay = "50%";

    [ObservableProperty]
    private bool _isNetworkConnected;

    [ObservableProperty]
    private bool _showQuickSettings;

    public TopBarViewModel(
        ISystemStatusService systemStatusService,
        IConfigService configService,
        IThemeService themeService)
    {
        _systemStatusService = systemStatusService;
        _configService = configService;
        _themeService = themeService;
        _systemStatusService.StatusChanged += OnStatusChanged;
        ApplyStatus(_systemStatusService.Current);
    }

    [RelayCommand]
    private void ToggleQuickSettings() => ShowQuickSettings = !ShowQuickSettings;

    [RelayCommand]
    private void OpenNotifications()
    {
        // Placeholder for notification center.
    }

    [RelayCommand]
    private async Task SetThemeAsync(string mode)
    {
        if (!Enum.TryParse<ThemeMode>(mode, true, out var themeMode))
            return;

        await _configService.UpdateAsync(c => c.Theme = themeMode).ConfigureAwait(false);
        _themeService.ApplyThemeMode(themeMode);
    }

    private void OnStatusChanged(object? sender, SystemStatusSnapshot snapshot) => ApplyStatus(snapshot);

    private void ApplyStatus(SystemStatusSnapshot snapshot)
    {
        DateTimeDisplay = snapshot.DateTimeDisplay;
        NetworkName = snapshot.NetworkName;
        IsNetworkConnected = snapshot.IsNetworkConnected;
        BatteryDisplay = snapshot.HasBattery ? $"{snapshot.BatteryPercent}%" : "AC";
        VolumeDisplay = snapshot.IsMuted ? "Muted" : $"{snapshot.VolumePercent}%";
    }
}
