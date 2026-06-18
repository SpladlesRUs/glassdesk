using GlassDesk.Core.Services;
using GlassDesk.Widgets;
using Microsoft.Extensions.DependencyInjection;

namespace GlassDesk.Widgets;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGlassDeskWidgets(this IServiceCollection services)
    {
        services.AddTransient<ClockWidget>();
        services.AddTransient<CalendarWidget>();
        services.AddTransient<RecentFilesWidget>();
        services.AddTransient<SystemStatsWidget>();
        return services;
    }
}
