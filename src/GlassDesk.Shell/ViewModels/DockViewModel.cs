using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GlassDesk.Core.Models;
using GlassDesk.Core.Services;

namespace GlassDesk.Shell.ViewModels;

public partial class DockViewModel : ObservableObject
{
    private readonly IAppDiscoveryService _appDiscoveryService;
    private readonly IAppLaunchService _appLaunchService;
    private readonly IConfigService _configService;

    public ObservableCollection<AppEntry> PinnedApps { get; } = [];
    public ObservableCollection<AppEntry> RunningApps { get; } = [];

    [ObservableProperty]
    private int _dockSize = 56;

    [ObservableProperty]
    private bool _magnificationEnabled = true;

    public DockViewModel(
        IAppDiscoveryService appDiscoveryService,
        IAppLaunchService appLaunchService,
        IConfigService configService)
    {
        _appDiscoveryService = appDiscoveryService;
        _appLaunchService = appLaunchService;
        _configService = configService;
        _configService.ConfigChanged += OnConfigChanged;
    }

    public async Task InitializeAsync()
    {
        await _appDiscoveryService.RefreshAsync().ConfigureAwait(false);
        ApplyConfig();
        RefreshApps();
    }

    public void RefreshApps()
    {
        var pinnedIds = _configService.Current.Dock.PinnedAppIds;
        PinnedApps.Clear();
        foreach (var id in pinnedIds)
        {
            var app = _appDiscoveryService.FindById(id);
            if (app is not null)
                PinnedApps.Add(app);
        }

        RunningApps.Clear();
        var pinnedSet = pinnedIds.ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var app in _appDiscoveryService.Apps.Where(a => a.IsRunning && !pinnedSet.Contains(a.Id)))
            RunningApps.Add(app);
    }

    [RelayCommand]
    private async Task LaunchAppAsync(AppEntry? app)
    {
        if (app is null)
            return;

        await _appLaunchService.LaunchAsync(app).ConfigureAwait(false);
        RefreshApps();
    }

    private void OnConfigChanged(object? sender, GlassDeskConfig config) => ApplyConfig();

    private void ApplyConfig()
    {
        DockSize = _configService.Current.Dock.Size;
        MagnificationEnabled = _configService.Current.Dock.Magnification;
    }
}
