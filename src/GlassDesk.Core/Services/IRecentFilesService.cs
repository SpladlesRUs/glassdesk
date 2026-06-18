using GlassDesk.Core.Models;

namespace GlassDesk.Core.Services;

public interface IRecentFilesService
{
    IReadOnlyList<RecentFileEntry> RecentFiles { get; }
    Task RefreshAsync(CancellationToken cancellationToken = default);
}
