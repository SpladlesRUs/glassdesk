using GlassDesk.Core.Models;
using GlassDesk.Core.Services;
using GlassDesk.Shell.ViewModels;
using GlassDesk.Themes;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace GlassDesk.Shell.Windows;

public sealed partial class SearchWindow : OverlayWindowBase
{
    private readonly IConfigService _configService;
    private readonly IThemeService _themeService;

    public SearchViewModel ViewModel { get; }

    public SearchWindow(SearchViewModel viewModel, IConfigService configService, IThemeService themeService)
    {
        ViewModel = viewModel;
        _configService = configService;
        _themeService = themeService;
        InitializeComponent();
        ViewModel.LaunchCompleted += (_, _) => AppWindow.Hide();
        KeyDown += OnKeyDown;
        SearchBox.KeyDown += OnSearchBoxKeyDown;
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
            ViewModel.SearchQuery = string.Empty;
            ViewModel.Refresh();
            ApplyLayout();
            AppWindow.Show();
            Activate();
            SearchBox.Focus(FocusState.Programmatic);
        }
    }

    private async void OnResultClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is AppEntry app)
        {
            ViewModel.SelectedIndex = ViewModel.Results.IndexOf(app);
            await ViewModel.LaunchSelectedCommand.ExecuteAsync(null);
        }
    }

    private async void OnSearchBoxKeyDown(object sender, KeyRoutedEventArgs e)
    {
        switch (e.Key)
        {
            case Windows.System.VirtualKey.Down:
                ViewModel.MoveSelection(1);
                e.Handled = true;
                break;
            case Windows.System.VirtualKey.Up:
                ViewModel.MoveSelection(-1);
                e.Handled = true;
                break;
            case Windows.System.VirtualKey.Enter:
                await ViewModel.LaunchSelectedCommand.ExecuteAsync(null);
                e.Handled = true;
                break;
        }
    }

    private void OnKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == Windows.System.VirtualKey.Escape)
            AppWindow.Hide();
    }
}
