using GlassDesk.Core.Models;
using GlassDesk.Core.Services;
using GlassDesk.Shell.ViewModels;
using GlassDesk.Themes;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace GlassDesk.Shell.Windows;

public sealed partial class LauncherWindow : OverlayWindowBase
{
    private readonly IConfigService _configService;
    private readonly IThemeService _themeService;

    public LauncherViewModel ViewModel { get; }

    public LauncherWindow(LauncherViewModel viewModel, IConfigService configService, IThemeService themeService)
    {
        ViewModel = viewModel;
        _configService = configService;
        _themeService = themeService;
        InitializeComponent();
        KeyDown += OnKeyDown;
    }

    public async Task InitializeAsync()
    {
        await ViewModel.InitializeAsync().ConfigureAwait(true);
        _themeService.Apply(this, _configService.Current);
        ApplyLayout();
    }

    public void ApplyLayout()
    {
        var workArea = GetPrimaryWorkArea();
        PositionInWorkArea(workArea.X, workArea.Y, workArea.Width, workArea.Height);
    }

    public void Toggle()
    {
        if (AppWindow.IsVisible)
            AppWindow.Hide();
        else
        {
            ViewModel.Refresh();
            ApplyLayout();
            AppWindow.Show();
            Activate();
        }
    }

    private async void OnAppItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is AppEntry app)
        {
            await ViewModel.LaunchAppCommand.ExecuteAsync(app);
            AppWindow.Hide();
        }
    }

    private void OnKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == Windows.System.VirtualKey.Escape)
            AppWindow.Hide();
    }
}
