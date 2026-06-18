using GlassDesk.Core.Models;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

namespace GlassDesk.Themes;

public sealed class ThemeService : IThemeService
{
    private ThemeMode _currentMode = ThemeMode.System;

    public event EventHandler? ThemeChanged;

    public void Apply(Window window, GlassDeskConfig config)
    {
        ApplyThemeMode(config.Theme);
        ApplyAccent(config.AccentColor);

        if (window.Content is FrameworkElement root)
        {
            root.RequestedTheme = _currentMode switch
            {
                ThemeMode.Light => ElementTheme.Light,
                ThemeMode.Dark => ElementTheme.Dark,
                _ => ElementTheme.Default
            };
        }

        if (MicaController.IsSupported())
        {
            window.SystemBackdrop = new MicaBackdrop
            {
                Kind = _currentMode == ThemeMode.Dark ? MicaKind.BaseAlt : MicaKind.Base
            };
        }
        else if (DesktopAcrylicController.IsSupported())
        {
            window.SystemBackdrop = new DesktopAcrylicBackdrop();
        }
    }

    public void ApplyThemeMode(ThemeMode mode)
    {
        if (mode == ThemeMode.System)
        {
            var settings = new Windows.UI.ViewManagement.UISettings();
            var foreground = settings.GetColorValue(Windows.UI.ViewManagement.UIColorType.Foreground);
            _currentMode = foreground.R > 128 ? ThemeMode.Light : ThemeMode.Dark;
        }
        else
        {
            _currentMode = mode;
        }

        ThemeChanged?.Invoke(this, EventArgs.Empty);
    }

    private static void ApplyAccent(string accentColor)
    {
        if (!TryParseColor(accentColor, out var color))
            return;

        Application.Current.Resources["GlassAccentBrush"] = new SolidColorBrush(color);
    }

    private static bool TryParseColor(string value, out Windows.UI.Color color)
    {
        color = default;
        if (string.IsNullOrWhiteSpace(value))
            return false;

        value = value.TrimStart('#');
        if (value.Length != 6 && value.Length != 8)
            return false;

        try
        {
            var a = value.Length == 8 ? byte.Parse(value[..2], System.Globalization.NumberStyles.HexNumber) : (byte)255;
            var r = byte.Parse(value.Substring(value.Length - 6, 2), System.Globalization.NumberStyles.HexNumber);
            var g = byte.Parse(value.Substring(value.Length - 4, 2), System.Globalization.NumberStyles.HexNumber);
            var b = byte.Parse(value.Substring(value.Length - 2, 2), System.Globalization.NumberStyles.HexNumber);
            color = Windows.UI.Color.FromArgb(a, r, g, b);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
