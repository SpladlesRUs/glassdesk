using GlassDesk.Core.Models;
using Microsoft.UI.Xaml;

namespace GlassDesk.Themes;

public interface IThemeService
{
    void Apply(Window window, GlassDeskConfig config);
    void ApplyThemeMode(ThemeMode mode);
    event EventHandler? ThemeChanged;
}
