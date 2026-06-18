using GlassDesk.Core.Models;
using GlassDesk.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace GlassDesk.Core;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGlassDeskCore(this IServiceCollection services)
    {
        services.AddSingleton<IConfigService, ConfigService>();
        services.AddSingleton<IAppDiscoveryService, AppDiscoveryService>();
        services.AddSingleton<IAppLaunchService, AppLaunchService>();
        services.AddSingleton<ISystemStatusService, SystemStatusService>();
        services.AddSingleton<IStartupService, StartupService>();
        services.AddSingleton<IRecentFilesService, RecentFilesService>();
        return services;
    }
}
