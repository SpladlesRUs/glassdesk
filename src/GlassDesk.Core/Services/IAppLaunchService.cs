using GlassDesk.Core.Models;

namespace GlassDesk.Core.Services;

public interface IAppLaunchService
{
    Task LaunchAsync(AppEntry app, CancellationToken cancellationToken = default);
    Task<bool> TryActivateRunningAsync(AppEntry app, CancellationToken cancellationToken = default);
}
