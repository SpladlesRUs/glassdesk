using System.Runtime.InteropServices;
using GlassDesk.App.Services;
using Microsoft.UI.Xaml;
using WinRT.Interop;

namespace GlassDesk.App;

public sealed class HotkeyWindow : Window
{
    private const int WmHotkey = 0x0312;
    private IntPtr _oldWndProc;
    private delegate IntPtr WndProcDelegate(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
    private WndProcDelegate? _wndProcDelegate;

    public HotkeyWindow()
    {
        Title = "GlassDesk Hotkeys";
        var appWindow = AppWindow;
        appWindow.Resize(new Windows.Graphics.SizeInt32(1, 1));
        appWindow.Hide();
        HookWndProc();
    }

    private void HookWndProc()
    {
        var hwnd = WindowNative.GetWindowHandle(this);
        _wndProcDelegate = WndProc;
        var newWndProc = Marshal.GetFunctionPointerForDelegate(_wndProcDelegate);
        _oldWndProc = SetWindowLongPtr(hwnd, GwlpWndproc, newWndProc);
    }

    private IntPtr WndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam)
    {
        if (msg == WmHotkey)
        {
            var app = Application.Current as App;
            if (app?.ProcessHotkey(wParam.ToInt32()) == true)
                return IntPtr.Zero;
        }

        return CallWindowProc(_oldWndProc, hWnd, msg, wParam, lParam);
    }

    private const int GwlpWndproc = -4;

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtr")]
    private static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

    [DllImport("user32.dll", EntryPoint = "SetWindowLong")]
    private static extern IntPtr SetWindowLongPtr32(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

    private static IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong) =>
        IntPtr.Size == 8
            ? SetWindowLongPtr64(hWnd, nIndex, dwNewLong)
            : SetWindowLongPtr32(hWnd, nIndex, dwNewLong);

    [DllImport("user32.dll")]
    private static extern IntPtr CallWindowProc(IntPtr lpPrevWndFunc, IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
}
