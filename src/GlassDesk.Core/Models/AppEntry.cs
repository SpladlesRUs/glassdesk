namespace GlassDesk.Core.Models;

public enum AppCategory
{
    All,
    Productivity,
    Creativity,
    Development,
    Entertainment,
    Utilities,
    Games
}

public sealed class AppEntry
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public string? IconPath { get; init; }
    public string? ExecutablePath { get; init; }
    public string? Arguments { get; init; }
    public string? PackageFamilyName { get; init; }
    public string? AppUserModelId { get; init; }
    public bool IsStoreApp { get; init; }
    public AppCategory Category { get; init; } = AppCategory.Utilities;
    public bool IsPinned { get; set; }
    public bool IsRunning { get; set; }
}
