using GlassDesk.Core.Models;

namespace GlassDesk.Core.Services;

public interface IConfigService
{
    GlassDeskConfig Current { get; }
    string ConfigPath { get; }
    event EventHandler<GlassDeskConfig>? ConfigChanged;
    Task LoadAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(CancellationToken cancellationToken = default);
    Task UpdateAsync(Action<GlassDeskConfig> mutate, CancellationToken cancellationToken = default);
}
