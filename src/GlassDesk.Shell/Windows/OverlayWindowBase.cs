using GlassDesk.Core.Utilities;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using WinRT.Interop;

namespace GlassDesk.Shell.Windows;

public abstract class OverlayWindowBase : Window
{
    private bool _configured;

    protected OverlayWindowBase()
    {
        ExtendsContentIntoTitleBar = true;
        Activated += OnActivated;
    }

    protected AppWindow AppWindowInstance => AppWindow;

    protected void ConfigureOverlay(bool topmost = true)
    {
        if (_configured)
            return;

        _configured = true;

        var appWindow = AppWindow;
        if (appWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.SetBorderAndTitleBar(false, false);
            presenter.IsResizable = false;
            presenter.IsMaximizable = false;
            presenter.IsMinimizable = false;
        }

        var hwnd = WindowNative.GetWindowHandle(this);
        var exStyle = NativeMethods.GetWindowLong(hwnd, NativeMethods.GWL_EXSTYLE);
        exStyle |= NativeMethods.WS_EX_TOOLWINDOW;
        if (topmost)
            exStyle |= NativeMethods.WS_EX_TOPMOST;
        NativeMethods.SetWindowLong(hwnd, NativeMethods.GWL_EXSTYLE, exStyle);
    }

    protected void PositionInWorkArea(int x, int y, int width, int height)
    {
        ConfigureOverlay();
        AppWindow.MoveAndResize(new Windows.Graphics.RectInt32(x, y, width, height));
        AppWindow.Show();
    }

    protected static Windows.Graphics.RectInt32 GetPrimaryWorkArea()
    {
        try
        {
            var displayArea = DisplayArea.Primary;
            return displayArea.WorkArea;
        }
        catch
        {
            return new Windows.Graphics.RectInt32(0, 0, 1920, 1080);
        }
    }

    private void OnActivated(object sender, WindowActivatedEventArgs args)
    {
        // Overlay windows should not steal focus from the desktop.
        if (args.WindowActivationState == WindowActivationState.CodeActivated)
        {
            // Allow activation for launcher/search only.
        }
    }
}
