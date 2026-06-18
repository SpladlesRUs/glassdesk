using GlassDesk.App.Services;
using GlassDesk.Core;
using GlassDesk.Core.Services;
using GlassDesk.Shell;
using GlassDesk.Widgets;
using H.NotifyIcon;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace GlassDesk.App;

public partial class App : Application
{
    private HotkeyWindow? _hotkeyWindow;
    private SettingsWindow? _settingsWindow;
    private GlobalHotkeyService? _hotkeyService;
    private SingleInstanceGuard? _singleInstanceGuard;
    private DesktopShellHost? _shellHost;
    private TaskbarIcon? _trayIcon;
    private IServiceProvider? _services;

    public App()
    {
        InitializeComponent();
        UnhandledException += (_, e) =>
        {
            System.Diagnostics.Debug.WriteLine(e.Exception);
            e.Handled = true;
        };
    }

    protected override async void OnLaunched(LaunchActivatedEventArgs args)
    {
        _singleInstanceGuard = new SingleInstanceGuard();
        if (!_singleInstanceGuard.IsFirstInstance)
        {
            Exit();
            return;
        }

        var services = new ServiceCollection();
        services.AddLogging(builder => builder.AddDebug());
        services.AddGlassDeskCore();
        services.AddGlassDeskShell();
        services.AddGlassDeskWidgets();
        services.AddSingleton<SettingsWindow>();
        services.AddSingleton<GlobalHotkeyService>();
        _services = services.BuildServiceProvider();

        var configService = _services.GetRequiredService<IConfigService>();
        await configService.LoadAsync().ConfigureAwait(true);

        var startupService = _services.GetRequiredService<IStartupService>();
        if (configService.Current.StartWithWindows != startupService.IsRegistered)
            await startupService.SetRegisteredAsync(configService.Current.StartWithWindows).ConfigureAwait(true);

        var systemStatus = _services.GetRequiredService<ISystemStatusService>();
        await systemStatus.StartAsync().ConfigureAwait(true);

        _shellHost = _services.GetRequiredService<DesktopShellHost>();
        await _shellHost.InitializeAsync().ConfigureAwait(true);

        _hotkeyWindow = new HotkeyWindow();
        _hotkeyService = _services.GetRequiredService<GlobalHotkeyService>();
        _hotkeyService.Register(_hotkeyWindow, configService.Current.Shortcuts);
        _hotkeyService.HotkeyPressed += OnHotkeyPressed;

        InitializeTray();
    }

    private void InitializeTray()
    {
        _trayIcon = new TaskbarIcon
        {
            ToolTipText = "GlassDesk"
        };

        var menu = new MenuFlyout();
        var launcherItem = new MenuFlyoutItem { Text = "Open Launcher" };
        launcherItem.Click += (_, _) => _shellHost?.Launcher.Toggle();
        var searchItem = new MenuFlyoutItem { Text = "Open Search" };
        searchItem.Click += (_, _) => _shellHost?.Search.Toggle();
        var settingsItem = new MenuFlyoutItem { Text = "Settings" };
        settingsItem.Click += (_, _) => OpenSettings();
        var exitItem = new MenuFlyoutItem { Text = "Exit" };
        exitItem.Click += (_, _) => Shutdown();

        menu.Items.Add(launcherItem);
        menu.Items.Add(searchItem);
        menu.Items.Add(settingsItem);
        menu.Items.Add(exitItem);
        _trayIcon.ContextFlyout = menu;
        _trayIcon.ForceCreate();
    }

    private void OpenSettings()
    {
        if (_services is null)
            return;

        _settingsWindow ??= _services.GetRequiredService<SettingsWindow>();
        _settingsWindow.Activate();
    }

    private void OnHotkeyPressed(object? sender, HotkeyAction action)
    {
        switch (action)
        {
            case HotkeyAction.Search:
                _shellHost?.Search.Toggle();
                break;
            case HotkeyAction.Launcher:
                _shellHost?.Launcher.Toggle();
                break;
            case HotkeyAction.ToggleWidgets:
                _shellHost?.ToggleWidgets();
                break;
            case HotkeyAction.ToggleDock:
                _shellHost?.ToggleDock();
                break;
            case HotkeyAction.Settings:
                OpenSettings();
                break;
        }
    }

    internal bool ProcessHotkey(int hotkeyId) => _hotkeyService?.ProcessMessage(hotkeyId) ?? false;

    private void Shutdown()
    {
        _shellHost?.Shutdown();
        _hotkeyService?.Dispose();
        _trayIcon?.Dispose();
        _singleInstanceGuard?.Dispose();
        Exit();
    }
}
