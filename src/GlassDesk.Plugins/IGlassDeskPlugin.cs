namespace GlassDesk.Plugins;

/// <summary>
/// Placeholder for future plugin loading. Out of scope for MVP v0.1.
/// </summary>
public interface IGlassDeskPlugin
{
    string Id { get; }
    string Name { get; }
    string Version { get; }
}
