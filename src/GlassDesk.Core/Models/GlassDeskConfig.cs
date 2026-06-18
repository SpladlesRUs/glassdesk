namespace GlassDesk.Core.Models;

public enum ThemeMode
{
    System,
    Light,
    Dark
}

public enum DockPosition
{
    Bottom,
    Left,
    Right
}

public enum TaskbarMode
{
    KeepVisible,
    UseWindowsAutoHide,
    HideWhileGlassDeskRunning
}

public sealed class GlassDeskConfig
{
    public bool StartWithWindows { get; set; } = true;
    public TaskbarMode HideWindowsTaskbar { get; set; } = TaskbarMode.KeepVisible;
    public ThemeMode Theme { get; set; } = ThemeMode.System;
    public string AccentColor { get; set; } = "#7AA2FF";
    public int BlurStrength { get; set; } = 80;
    public DockConfig Dock { get; set; } = new();
    public TopBarConfig TopBar { get; set; } = new();
    public WidgetsConfig Widgets { get; set; } = new();
    public ShortcutsConfig Shortcuts { get; set; } = new();
    public List<string> RecentlyUsedAppIds { get; set; } = [];
}

public sealed class DockConfig
{
    public DockPosition Position { get; set; } = DockPosition.Bottom;
    public int Size { get; set; } = 56;
    public bool Magnification { get; set; } = true;
    public bool AutoHide { get; set; }
    public List<string> PinnedAppIds { get; set; } = [];
}

public sealed class TopBarConfig
{
    public bool Enabled { get; set; } = true;
}

public sealed class WidgetsConfig
{
    public bool Enabled { get; set; } = true;
    public bool Weather { get; set; }
    public bool Calendar { get; set; } = true;
    public bool RecentFiles { get; set; } = true;
    public bool SystemStats { get; set; } = true;
    public bool Clock { get; set; } = true;
}

public sealed class ShortcutsConfig
{
    public string Search { get; set; } = "Ctrl+Space";
    public string Launcher { get; set; } = "Ctrl+Alt+Space";
    public string ToggleWidgets { get; set; } = "Ctrl+Alt+W";
    public string ToggleDock { get; set; } = "Ctrl+Alt+D";
    public string Settings { get; set; } = "Ctrl+Alt+S";
}
