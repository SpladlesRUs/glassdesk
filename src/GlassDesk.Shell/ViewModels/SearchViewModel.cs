using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GlassDesk.Core.Models;
using GlassDesk.Core.Services;

namespace GlassDesk.Shell.ViewModels;

public partial class SearchViewModel : ObservableObject
{
    private readonly IAppDiscoveryService _appDiscoveryService;
    private readonly IAppLaunchService _appLaunchService;

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private int _selectedIndex;

    public ObservableCollection<AppEntry> Results { get; } = [];

    public event EventHandler? LaunchCompleted;

    public SearchViewModel(IAppDiscoveryService appDiscoveryService, IAppLaunchService appLaunchService)
    {
        _appDiscoveryService = appDiscoveryService;
        _appLaunchService = appLaunchService;
    }

    public async Task InitializeAsync()
    {
        await _appDiscoveryService.RefreshAsync().ConfigureAwait(false);
        Refresh();
    }

    partial void OnSearchQueryChanged(string value)
    {
        SelectedIndex = 0;
        Refresh();
    }

    public void Refresh()
    {
        Results.Clear();
        foreach (var app in _appDiscoveryService.Search(SearchQuery))
            Results.Add(app);
    }

    [RelayCommand]
    public async Task LaunchSelectedAsync()
    {
        if (Results.Count == 0)
            return;

        var index = Math.Clamp(SelectedIndex, 0, Results.Count - 1);
        await _appLaunchService.LaunchAsync(Results[index]).ConfigureAwait(false);
        LaunchCompleted?.Invoke(this, EventArgs.Empty);
    }

    public void MoveSelection(int delta)
    {
        if (Results.Count == 0)
            return;

        SelectedIndex = (SelectedIndex + delta + Results.Count) % Results.Count;
    }
}
