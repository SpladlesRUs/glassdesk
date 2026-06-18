using GlassDesk.Core.Models;
using GlassDesk.Core.Services;
using GlassDesk.Themes;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace GlassDesk.App;

public sealed partial class SettingsWindow : Window
{
    private readonly IConfigService _configService;
    private readonly IStartupService _startupService;
    private readonly IThemeService _themeService;

    public SettingsWindow(IConfigService configService, IStartupService startupService, IThemeService themeService)
    {
        _configService = configService;
        _startupService = startupService;
        _themeService = themeService;
        InitializeComponent();
        Title = "GlassDesk Settings";
        _themeService.Apply(this, _configService.Current);
        LoadState();
    }

    private void LoadState()
    {
        var config = _configService.Current;
        StartWithWindowsToggle.IsOn = config.StartWithWindows;
        TopBarToggle.IsOn = config.TopBar.Enabled;
        WidgetsToggle.IsOn = config.Widgets.Enabled;
        DockSizeSlider.Value = config.Dock.Size;
        MagnificationToggle.IsOn = config.Dock.Magnification;
        AutoHideDockToggle.IsOn = config.Dock.AutoHide;
        CalendarWidgetToggle.IsOn = config.Widgets.Calendar;
        RecentFilesWidgetToggle.IsOn = config.Widgets.RecentFiles;
        SystemStatsWidgetToggle.IsOn = config.Widgets.SystemStats;
        ClockWidgetToggle.IsOn = config.Widgets.Clock;
        AccentColorBox.Text = config.AccentColor;
        BlurStrengthSlider.Value = config.BlurStrength;

        TaskbarModeBox.SelectedIndex = config.HideWindowsTaskbar switch
        {
            TaskbarMode.UseWindowsAutoHide => 1,
            TaskbarMode.HideWhileGlassDeskRunning => 2,
            _ => 0
        };

        ThemeBox.SelectedIndex = config.Theme switch
        {
            ThemeMode.Light => 1,
            ThemeMode.Dark => 2,
            _ => 0
        };

        DockPositionBox.SelectedIndex = config.Dock.Position switch
        {
            DockPosition.Left => 1,
            DockPosition.Right => 2,
            _ => 0
        };

        SearchShortcutText.Text = config.Shortcuts.Search;
        LauncherShortcutText.Text = config.Shortcuts.Launcher;
        WidgetsShortcutText.Text = config.Shortcuts.ToggleWidgets;
        DockShortcutText.Text = config.Shortcuts.ToggleDock;
        SettingsShortcutText.Text = config.Shortcuts.Settings;
    }

    private async void OnSaveClicked(object sender, RoutedEventArgs e)
    {
        await _configService.UpdateAsync(config =>
        {
            config.StartWithWindows = StartWithWindowsToggle.IsOn;
            config.TopBar.Enabled = TopBarToggle.IsOn;
            config.Widgets.Enabled = WidgetsToggle.IsOn;
            config.Dock.Size = (int)DockSizeSlider.Value;
            config.Dock.Magnification = MagnificationToggle.IsOn;
            config.Dock.AutoHide = AutoHideDockToggle.IsOn;
            config.Widgets.Calendar = CalendarWidgetToggle.IsOn;
            config.Widgets.RecentFiles = RecentFilesWidgetToggle.IsOn;
            config.Widgets.SystemStats = SystemStatsWidgetToggle.IsOn;
            config.Widgets.Clock = ClockWidgetToggle.IsOn;
            config.AccentColor = AccentColorBox.Text.Trim();
            config.BlurStrength = (int)BlurStrengthSlider.Value;
            config.HideWindowsTaskbar = TaskbarModeBox.SelectedIndex switch
            {
                1 => TaskbarMode.UseWindowsAutoHide,
                2 => TaskbarMode.HideWhileGlassDeskRunning,
                _ => TaskbarMode.KeepVisible
            };
            config.Theme = ThemeBox.SelectedIndex switch
            {
                1 => ThemeMode.Light,
                2 => ThemeMode.Dark,
                _ => ThemeMode.System
            };
            config.Dock.Position = DockPositionBox.SelectedIndex switch
            {
                1 => DockPosition.Left,
                2 => DockPosition.Right,
                _ => DockPosition.Bottom
            };
        }).ConfigureAwait(true);

        await _startupService.SetRegisteredAsync(_configService.Current.StartWithWindows).ConfigureAwait(true);
        _themeService.Apply(this, _configService.Current);
    }
}
