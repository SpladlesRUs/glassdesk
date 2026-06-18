using GlassDesk.Core.Models;
using Microsoft.Extensions.Logging;

namespace GlassDesk.Core.Services;

public sealed class RecentFilesService : IRecentFilesService
{
    private readonly ILogger<RecentFilesService> _logger;
    private List<RecentFileEntry> _recentFiles = [];

    public RecentFilesService(ILogger<RecentFilesService> logger)
    {
        _logger = logger;
    }

    public IReadOnlyList<RecentFileEntry> RecentFiles => _recentFiles;

    public Task RefreshAsync(CancellationToken cancellationToken = default)
    {
        var entries = new List<RecentFileEntry>();

        try
        {
            var recentFolder = Environment.GetFolderPath(Environment.SpecialFolder.Recent);
            if (Directory.Exists(recentFolder))
            {
                foreach (var file in Directory.EnumerateFiles(recentFolder, "*.lnk")
                             .Select(f => new FileInfo(f))
                             .OrderByDescending(f => f.LastAccessTime)
                             .Take(8))
                {
                    entries.Add(new RecentFileEntry
                    {
                        Name = Path.GetFileNameWithoutExtension(file.Name),
                        Path = file.FullName,
                        LastAccessed = file.LastAccessTime
                    });
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Failed to read recent files");
        }

        _recentFiles = entries;
        return Task.CompletedTask;
    }
}
