using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GlassDesk.Core.Models;
using GlassDesk.Core.Services;

namespace GlassDesk.Shell.ViewModels;

public partial class LauncherViewModel : ObservableObject
{
    private readonly IAppDiscoveryService _appDiscoveryService;
    private readonly IAppLaunchService _appLaunchService;
    private readonly IConfigService _configService;

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private AppCategory _selectedCategory = AppCategory.All;

    public ObservableCollection<AppEntry> FilteredApps { get; } = [];
    public ObservableCollection<AppEntry> PinnedApps { get; } = [];
    public ObservableCollection<AppEntry> RecentApps { get; } = [];

    public IReadOnlyList<AppCategory> Categories { get; } =
    [
        AppCategory.All,
        AppCategory.Productivity,
        AppCategory.Creativity,
        AppCategory.Development,
        AppCategory.Entertainment,
        AppCategory.Utilities,
        AppCategory.Games
    ];

    public LauncherViewModel(
        IAppDiscoveryService appDiscoveryService,
        IAppLaunchService appLaunchService,
        IConfigService configService)
    {
        _appDiscoveryService = appDiscoveryService;
        _appLaunchService = appLaunchService;
        _configService = configService;
    }

    public async Task InitializeAsync()
    {
        await _appDiscoveryService.RefreshAsync().ConfigureAwait(false);
        Refresh();
    }

    partial void OnSearchQueryChanged(string value) => Refresh();
    partial void OnSelectedCategoryChanged(AppCategory value) => Refresh();

    public void Refresh()
    {
        PinnedApps.Clear();
        foreach (var id in _configService.Current.Dock.PinnedAppIds)
        {
            var app = _appDiscoveryService.FindById(id);
            if (app is not null)
                PinnedApps.Add(app);
        }

        RecentApps.Clear();
        foreach (var id in _configService.Current.RecentlyUsedAppIds)
        {
            var app = _appDiscoveryService.FindById(id);
            if (app is not null)
                RecentApps.Add(app);
        }

        FilteredApps.Clear();
        foreach (var app in _appDiscoveryService.Search(SearchQuery, SelectedCategory))
            FilteredApps.Add(app);
    }

    [RelayCommand]
    private async Task LaunchAppAsync(AppEntry? app)
    {
        if (app is null)
            return;

        await _appLaunchService.LaunchAsync(app).ConfigureAwait(false);
        Refresh();
    }

    [RelayCommand]
    private void SelectCategory(AppCategory category) => SelectedCategory = category;
}
