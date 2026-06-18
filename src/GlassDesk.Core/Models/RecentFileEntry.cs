namespace GlassDesk.Core.Models;

public sealed class RecentFileEntry
{
    public required string Name { get; init; }
    public required string Path { get; init; }
    public DateTimeOffset LastAccessed { get; init; }
}
