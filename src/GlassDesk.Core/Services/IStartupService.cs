namespace GlassDesk.Core.Services;

public interface IStartupService
{
    bool IsRegistered { get; }
    Task SetRegisteredAsync(bool enabled, CancellationToken cancellationToken = default);
}
