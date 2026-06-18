using GlassDesk.Core.Services;
using GlassDesk.Themes;
using GlassDesk.Widgets;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace GlassDesk.Shell.Windows;

public sealed partial class WidgetHostWindow : OverlayWindowBase
{
    private readonly IServiceProvider _services;
    private readonly IConfigService _configService;
    private readonly IThemeService _themeService;

    public WidgetHostWindow(IServiceProvider services, IConfigService configService, IThemeService themeService)
    {
        _services = services;
        _configService = configService;
        _themeService = themeService;
        InitializeComponent();
        _configService.ConfigChanged += (_, _) => RebuildWidgets();
    }

    public Task InitializeAsync()
    {
        _themeService.Apply(this, _configService.Current);
        RebuildWidgets();
        ApplyLayout();
        return Task.CompletedTask;
    }

    public void ApplyLayout()
    {
        var workArea = GetPrimaryWorkArea();
        PositionInWorkArea(workArea.X, workArea.Y, workArea.Width, workArea.Height);
    }

    private void RebuildWidgets()
    {
        WidgetStack.Children.Clear();
        var config = _configService.Current.Widgets;

        if (config.Clock)
            WidgetStack.Children.Add(_services.GetRequiredService<ClockWidget>());
        if (config.Calendar)
            WidgetStack.Children.Add(_services.GetRequiredService<CalendarWidget>());
        if (config.RecentFiles)
            WidgetStack.Children.Add(_services.GetRequiredService<RecentFilesWidget>());
        if (config.SystemStats)
            WidgetStack.Children.Add(_services.GetRequiredService<SystemStatsWidget>());
    }
}
