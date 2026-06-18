using GlassDesk.Core.Utilities;
using Microsoft.UI.Xaml;
using WinRT.Interop;

namespace GlassDesk.App.Services;

public enum HotkeyAction
{
    Search = 1,
    Launcher = 2,
    ToggleWidgets = 3,
    ToggleDock = 4,
    Settings = 5
}

public sealed class GlobalHotkeyService : IDisposable
{
    private readonly Dictionary<int, HotkeyAction> _registered = new();
    private IntPtr _hwnd;
    private bool _disposed;

    public event EventHandler<HotkeyAction>? HotkeyPressed;

    public void Register(Window window, Core.Models.ShortcutsConfig shortcuts)
    {
        _hwnd = WindowNative.GetWindowHandle(window);
        TryRegister(HotkeyAction.Search, shortcuts.Search);
        TryRegister(HotkeyAction.Launcher, shortcuts.Launcher);
        TryRegister(HotkeyAction.ToggleWidgets, shortcuts.ToggleWidgets);
        TryRegister(HotkeyAction.ToggleDock, shortcuts.ToggleDock);
        TryRegister(HotkeyAction.Settings, shortcuts.Settings);
    }

    public bool ProcessMessage(int hotkeyId)
    {
        if (_registered.TryGetValue(hotkeyId, out var action))
        {
            HotkeyPressed?.Invoke(this, action);
            return true;
        }

        return false;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        foreach (var id in _registered.Keys)
            NativeMethods.UnregisterHotKey(_hwnd, id);

        _registered.Clear();
        _disposed = true;
    }

    private void TryRegister(HotkeyAction action, string shortcut)
    {
        if (!ShortcutParser.TryParse(shortcut, out var modifiers, out var virtualKey))
            return;

        var id = (int)action;
        if (NativeMethods.RegisterHotKey(_hwnd, id, modifiers, virtualKey))
            _registered[id] = action;
    }
}
