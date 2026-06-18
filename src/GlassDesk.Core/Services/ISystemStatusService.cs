using GlassDesk.Core.Models;

namespace GlassDesk.Core.Services;

public interface ISystemStatusService
{
    SystemStatusSnapshot Current { get; }
    event EventHandler<SystemStatusSnapshot>? StatusChanged;
    Task StartAsync(CancellationToken cancellationToken = default);
    Task StopAsync();
}
