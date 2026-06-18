using GlassDesk.Core.Services;
using GlassDesk.Shell.Services;
using GlassDesk.Shell.ViewModels;
using GlassDesk.Shell.Windows;
using GlassDesk.Themes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace GlassDesk.Shell;

public sealed class DesktopShellHost
{
    private readonly IServiceProvider _services;
    private readonly ILogger<DesktopShellHost> _logger;
    private readonly IConfigService _configService;
    private readonly ITaskbarService _taskbarService;
    private readonly System.Timers.Timer _refreshTimer;

    private DockWindow? _dockWindow;
    private TopBarWindow? _topBarWindow;
    private LauncherWindow? _launcherWindow;
    private SearchWindow? _searchWindow;
    private WidgetHostWindow? _widgetHostWindow;

    public DesktopShellHost(IServiceProvider services)
    {
        _services = services;
        _logger = services.GetRequiredService<ILogger<DesktopShellHost>>();
        _configService = services.GetRequiredService<IConfigService>();
        _taskbarService = services.GetRequiredService<ITaskbarService>();
        _refreshTimer = new System.Timers.Timer(5000) { AutoReset = true };
        _refreshTimer.Elapsed += (_, _) => RefreshRunningApps();
        _configService.ConfigChanged += OnConfigChanged;
    }

    public LauncherWindow Launcher => _launcherWindow ?? throw new InvalidOperationException("Shell not initialized");
    public SearchWindow Search => _searchWindow ?? throw new InvalidOperationException("Shell not initialized");
    public DockWindow Dock => _dockWindow ?? throw new InvalidOperationException("Shell not initialized");

    public async Task InitializeAsync()
    {
        _dockWindow = _services.GetRequiredService<DockWindow>();
        _topBarWindow = _services.GetRequiredService<TopBarWindow>();
        _launcherWindow = _services.GetRequiredService<LauncherWindow>();
        _searchWindow = _services.GetRequiredService<SearchWindow>();
        _widgetHostWindow = _services.GetRequiredService<WidgetHostWindow>();

        await _dockWindow.InitializeAsync().ConfigureAwait(true);
        _topBarWindow.ApplyLayout();
        await _launcherWindow.InitializeAsync().ConfigureAwait(true);
        await _searchWindow.InitializeAsync().ConfigureAwait(true);
        await _widgetHostWindow.InitializeAsync().ConfigureAwait(true);

        ApplyVisibility();
        _taskbarService.ApplyMode(_configService.Current.HideWindowsTaskbar);
        _refreshTimer.Start();
        _logger.LogInformation("Desktop shell initialized");
    }

    public void ToggleDock()
    {
        if (_dockWindow is null)
            return;

        if (_dockWindow.AppWindow.IsVisible)
            _dockWindow.AppWindow.Hide();
        else
            _dockWindow.AppWindow.Show();
    }

    public void ToggleWidgets()
    {
        if (_widgetHostWindow is null)
            return;

        if (_widgetHostWindow.AppWindow.IsVisible)
            _widgetHostWindow.AppWindow.Hide();
        else
            _widgetHostWindow.AppWindow.Show();
    }

    public void Shutdown()
    {
        _refreshTimer.Stop();
        _taskbarService.Restore();
    }

    private void RefreshRunningApps() => _dockWindow?.RefreshRunning();

    private void OnConfigChanged(object? sender, Core.Models.GlassDeskConfig config)
    {
        ApplyVisibility();
        _dockWindow?.ApplyLayout();
        _topBarWindow?.ApplyLayout();
        _widgetHostWindow?.ApplyLayout();
        _taskbarService.ApplyMode(config.HideWindowsTaskbar);
    }

    private void ApplyVisibility()
    {
        var config = _configService.Current;

        if (_topBarWindow is not null)
        {
            if (config.TopBar.Enabled)
                _topBarWindow.AppWindow.Show();
            else
                _topBarWindow.AppWindow.Hide();
        }

        if (_widgetHostWindow is not null)
        {
            if (config.Widgets.Enabled)
                _widgetHostWindow.AppWindow.Show();
            else
                _widgetHostWindow.AppWindow.Hide();
        }

        _dockWindow?.AppWindow.Show();
    }
}
