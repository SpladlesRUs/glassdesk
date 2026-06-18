using System.Diagnostics;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Controls;

namespace GlassDesk.Widgets;

public sealed partial class SystemStatsWidget : UserControl
{
    private readonly DispatcherTimer _timer;
    private TimeSpan _lastCpuTime;
    private DateTime _lastSample = DateTime.UtcNow;

    public SystemStatsWidget()
    {
        InitializeComponent();
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
        _timer.Tick += (_, _) => UpdateStats();
        Loaded += (_, _) =>
        {
            _lastCpuTime = Process.GetCurrentProcess().TotalProcessorTime;
            _lastSample = DateTime.UtcNow;
            UpdateStats();
            _timer.Start();
        };
        Unloaded += (_, _) => _timer.Stop();
    }

    private void UpdateStats()
    {
        var process = Process.GetCurrentProcess();
        var now = DateTime.UtcNow;
        var cpuUsedMs = (process.TotalProcessorTime - _lastCpuTime).TotalMilliseconds;
        var elapsedMs = (now - _lastSample).TotalMilliseconds;
        var cpuPercent = elapsedMs <= 0 ? 0 : cpuUsedMs / (Environment.ProcessorCount * elapsedMs) * 100;
        _lastCpuTime = process.TotalProcessorTime;
        _lastSample = now;

        var workingSetMb = process.WorkingSet64 / (1024.0 * 1024.0);
        CpuText.Text = $"CPU ~{cpuPercent:0}%";
        MemoryText.Text = $"GlassDesk RAM {workingSetMb:0} MB";
    }
}
