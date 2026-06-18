using GlassDesk.Core.Models;

namespace GlassDesk.Core.Services;

public interface IAppDiscoveryService
{
    IReadOnlyList<AppEntry> Apps { get; }
    Task RefreshAsync(CancellationToken cancellationToken = default);
    AppEntry? FindById(string id);
    IEnumerable<AppEntry> Search(string query, AppCategory category = AppCategory.All);
}
