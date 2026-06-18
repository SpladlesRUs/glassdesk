using GlassDesk.Core.Services;
using Microsoft.UI.Xaml.Controls;

namespace GlassDesk.Widgets;

public sealed partial class RecentFilesWidget : UserControl
{
    private readonly IRecentFilesService _recentFilesService;

    public RecentFilesWidget(IRecentFilesService recentFilesService)
    {
        _recentFilesService = recentFilesService;
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        await _recentFilesService.RefreshAsync().ConfigureAwait(true);
        FilesList.ItemsSource = _recentFilesService.RecentFiles;
    }
}
