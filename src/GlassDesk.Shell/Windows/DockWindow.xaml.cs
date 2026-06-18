using GlassDesk.Core.Models;
using GlassDesk.Core.Services;
using GlassDesk.Shell.Services;
using GlassDesk.Shell.ViewModels;
using GlassDesk.Themes;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace GlassDesk.Shell.Windows;

public sealed partial class DockWindow : OverlayWindowBase
{
    private readonly IRunningAppsService _runningAppsService;
    private readonly IConfigService _configService;
    private readonly IThemeService _themeService;

    public DockViewModel ViewModel { get; }

    public DockWindow(
        DockViewModel viewModel,
        IRunningAppsService runningAppsService,
        IConfigService configService,
        IThemeService themeService)
    {
        ViewModel = viewModel;
        _runningAppsService = runningAppsService;
        _configService = configService;
        _themeService = themeService;
        InitializeComponent();
        _configService.ConfigChanged += OnConfigChanged;
    }

    public async Task InitializeAsync()
    {
        await ViewModel.InitializeAsync().ConfigureAwait(true);
        _themeService.Apply(this, _configService.Current);
        ApplyLayout();
        RefreshRunning();
    }

    public void RefreshRunning()
    {
        _runningAppsService.RefreshRunningState(ViewModel.PinnedApps.Concat(ViewModel.RunningApps).ToList());
        ViewModel.RefreshApps();
    }

    public void ApplyLayout()
    {
        var workArea = GetPrimaryWorkArea();
        var dockSize = _configService.Current.Dock.Size;
        var margin = 80;

        switch (_configService.Current.Dock.Position)
        {
            case Core.Models.DockPosition.Left:
                PositionInWorkArea(workArea.X, workArea.Y, dockSize + margin, workArea.Height);
                break;
            case Core.Models.DockPosition.Right:
                PositionInWorkArea(workArea.X + workArea.Width - dockSize - margin, workArea.Y, dockSize + margin, workArea.Height);
                break;
            default:
                PositionInWorkArea(workArea.X, workArea.Y + workArea.Height - dockSize - margin, workArea.Width, dockSize + margin);
                break;
        }
    }

    private void OnConfigChanged(object? sender, Core.Models.GlassDeskConfig e) => ApplyLayout();

    private async void OnAppClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: AppEntry app })
            await ViewModel.LaunchAppCommand.ExecuteAsync(app);
    }

    private void OnPointerMoved(object sender, PointerRoutedEventArgs e)
    {
        if (!ViewModel.MagnificationEnabled)
            return;

        // Simple magnification handled via visual states in a later pass.
    }
}
