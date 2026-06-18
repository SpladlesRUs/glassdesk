using GlassDesk.Core.Services;
using GlassDesk.Shell.ViewModels;
using GlassDesk.Themes;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace GlassDesk.Shell.Windows;

public sealed partial class TopBarWindow : OverlayWindowBase
{
    private readonly IConfigService _configService;
    private readonly IThemeService _themeService;
    private readonly Flyout _quickSettingsFlyout;

    public TopBarViewModel ViewModel { get; }

    public TopBarWindow(TopBarViewModel viewModel, IConfigService configService, IThemeService themeService)
    {
        ViewModel = viewModel;
        _configService = configService;
        _themeService = themeService;
        InitializeComponent();

        _quickSettingsFlyout = new Flyout { Placement = Microsoft.UI.Xaml.Controls.Primitives.FlyoutPlacementMode.Bottom };
        var panel = new StackPanel { Width = 280, Spacing = 12 };
        panel.Children.Add(new TextBlock { Text = "Quick Settings", FontWeight = Microsoft.UI.Text.FontWeights.SemiBold });
        panel.Children.Add(new TextBlock { Text = "Wi-Fi and Bluetooth are read-only in MVP." });
        panel.Children.Add(new Slider { Header = "Volume (coming soon)", IsEnabled = false, Value = 50 });
        panel.Children.Add(new Slider { Header = "Brightness (coming soon)", IsEnabled = false, Value = 70 });

        var themeRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        var lightBtn = new Button { Content = "Light" };
        lightBtn.Click += async (_, _) => await ViewModel.SetThemeCommand.ExecuteAsync("Light");
        var darkBtn = new Button { Content = "Dark" };
        darkBtn.Click += async (_, _) => await ViewModel.SetThemeCommand.ExecuteAsync("Dark");
        var systemBtn = new Button { Content = "System" };
        systemBtn.Click += async (_, _) => await ViewModel.SetThemeCommand.ExecuteAsync("System");
        themeRow.Children.Add(lightBtn);
        themeRow.Children.Add(darkBtn);
        themeRow.Children.Add(systemBtn);
        panel.Children.Add(themeRow);
        _quickSettingsFlyout.Content = panel;
    }

    public void ApplyLayout()
    {
        var workArea = GetPrimaryWorkArea();
        PositionInWorkArea(workArea.X, workArea.Y, workArea.Width, 40);
        _themeService.Apply(this, _configService.Current);
    }

    private void OnQuickSettingsClick(object sender, RoutedEventArgs e) => _quickSettingsFlyout.ShowAt(QuickSettingsButton);
}
