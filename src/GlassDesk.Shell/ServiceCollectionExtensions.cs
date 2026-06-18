using GlassDesk.Shell.Services;
using GlassDesk.Shell.ViewModels;
using GlassDesk.Shell.Windows;
using GlassDesk.Themes;
using Microsoft.Extensions.DependencyInjection;

namespace GlassDesk.Shell;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGlassDeskShell(this IServiceCollection services)
    {
        services.AddSingleton<IThemeService, ThemeService>();
        services.AddSingleton<IRunningAppsService, RunningAppsService>();
        services.AddSingleton<ITaskbarService, TaskbarService>();
        services.AddSingleton<DockViewModel>();
        services.AddSingleton<TopBarViewModel>();
        services.AddSingleton<LauncherViewModel>();
        services.AddSingleton<SearchViewModel>();
        services.AddSingleton<DockWindow>();
        services.AddSingleton<TopBarWindow>();
        services.AddSingleton<LauncherWindow>();
        services.AddSingleton<SearchWindow>();
        services.AddSingleton<WidgetHostWindow>();
        services.AddSingleton<DesktopShellHost>();
        return services;
    }
}
