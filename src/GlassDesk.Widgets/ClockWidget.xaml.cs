using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Controls;

namespace GlassDesk.Widgets;

public sealed partial class ClockWidget : UserControl
{
    private readonly DispatcherTimer _timer;

    public ClockWidget()
    {
        InitializeComponent();
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += (_, _) => UpdateClock();
        Loaded += (_, _) =>
        {
            UpdateClock();
            _timer.Start();
        };
        Unloaded += (_, _) => _timer.Stop();
    }

    private void UpdateClock()
    {
        var now = DateTime.Now;
        TimeText.Text = now.ToString("h:mm tt");
        DateText.Text = now.ToString("dddd, MMMM d");
    }
}
